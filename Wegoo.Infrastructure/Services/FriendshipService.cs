using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Persistance;
using static Wegoo.Utilities.Abstractions.Consts.SharedData.FriendshipRequestStatus;

namespace Wegoo.Infrastructure.Services;

public class FriendshipService(AppDbContext context) : IFriendshipService
{
    private readonly AppDbContext _context = context;

    public async Task<bool> SendFriendRequestAsync(
        string senderId,
        string reciverId,
        CancellationToken cancellationToken = default)
    {
        // invalid request
        if (string.IsNullOrWhiteSpace(senderId) ||
            string.IsNullOrWhiteSpace(reciverId) ||
            senderId == reciverId)
            return false;

        // check users exist
        var usersExist = await _context.Users
            .Where(u =>
                u.Id == senderId ||
                u.Id == reciverId)
            .CountAsync(cancellationToken);

        if (usersExist != 2)
            return false;

        // already friends
        var alreadyFriends = await _context.Friendships
            .AnyAsync(f =>

                (
                    f.SenderId == senderId &&
                    f.ReciverId == reciverId
                )

                ||

                (
                    f.SenderId == reciverId &&
                    f.ReciverId == senderId
                ),

                cancellationToken);

        if (alreadyFriends)
            return false;

        // request already exists
        var requestExists = await _context.FriendshipRequests
            .AnyAsync(r =>

                ((
                    r.SenderId == senderId &&
                    r.ReciverId == reciverId
                )

                ||

                (
                    r.SenderId == reciverId &&
                    r.ReciverId == senderId
                ))
                &&
                r.Status == Pending
                ,
                cancellationToken);

        if (requestExists)
            return false;

        // create request
        var request = new FriendshipRequest
        {
            SenderId = senderId,
            ReciverId = reciverId,
            Status = Pending,
            CreatedDate = DateTime.UtcNow
        };

        await _context.FriendshipRequests
            .AddAsync(request, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<FriendshipRequest> ManageFriendshipRequstAsync(
        int requestId,
        string newStatus,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database
                .BeginTransactionAsync(cancellationToken);

        try
        {
            var friendshipRequest = await _context.FriendshipRequests
                .SingleOrDefaultAsync(r =>
                    r.Id == requestId &&
                    r.Status == Pending,
                    cancellationToken);

            if (friendshipRequest == null)
                return new FriendshipRequest();

            // accept request
            if (newStatus == Accepted)
            {
                var alreadyFriends = await _context.Friendships
                    .AnyAsync(f =>

                        (
                            f.SenderId == friendshipRequest.SenderId &&
                            f.ReciverId == friendshipRequest.ReciverId
                        )

                        ||

                        (
                            f.SenderId == friendshipRequest.ReciverId &&
                            f.ReciverId == friendshipRequest.SenderId
                        ),

                        cancellationToken);

                if (!alreadyFriends)
                {
                    var friendship = new Friendship
                    {
                        SenderId = friendshipRequest.SenderId,
                        ReciverId = friendshipRequest.ReciverId,
                        CreatedDate = DateTime.UtcNow
                    };

                    await _context.Friendships
                        .AddAsync(friendship, cancellationToken);
                }

                // follow after friendship automatically
                // sender become the follower of reciever
                await AddFollowAsync(friendshipRequest.SenderId, friendshipRequest.ReciverId, cancellationToken);
            }

            friendshipRequest.Status = newStatus;
            friendshipRequest.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return friendshipRequest;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task RemoveFriendshipAsync(
        string senderId,
        string reciverId,
        CancellationToken cancellationToken = default)
    {
        var friendship = await _context.Friendships
            .SingleOrDefaultAsync(f =>

                (
                    f.SenderId == senderId &&
                    f.ReciverId == reciverId
                )

                ||

                (
                    f.SenderId == reciverId &&
                    f.ReciverId == senderId
                ),

                cancellationToken);

        if (friendship == null)
            return;

        _context.Friendships.Remove(friendship);

        var requests = await _context.FriendshipRequests.Where(
                r => (r.SenderId == friendship.SenderId && r.ReciverId == friendship.ReciverId) &&
                (r.ReciverId == friendship.SenderId && r.SenderId == friendship.ReciverId))
                .ToListAsync(cancellationToken);

        if (requests.Any())
            _context.RemoveRange(requests);

        await _context.SaveChangesAsync(cancellationToken);

        //remove following for the sender 
        await RemoveFollowAsync(senderId, reciverId, cancellationToken);

    }

    public async Task<IEnumerable<SuggestedFriendDto>>
    GetSuggestedFriendsAsync(
        string userId,
        int size,
        List<Friendship> allFriendships,
        CancellationToken cancellationToken = default)
    {
        var currentUserFriendsIds =
            GetFriendsOfUser(userId, allFriendships)
            .ToHashSet();

        // exclude current user + current friends
        var excludedUserIds = currentUserFriendsIds.ToList();
        excludedUserIds.Add(userId);

        // pending requests
        var pendingRequestsIds = await _context.FriendshipRequests
            .Where(r =>

                (
                    r.SenderId == userId ||
                    r.ReciverId == userId
                )

                &&

                r.Status == Pending)

            .Select(r =>
                r.SenderId == userId
                    ? r.ReciverId
                    : r.SenderId)

            .ToHashSetAsync(cancellationToken);

        // STEP 1 => LOAD USERS
        var users = await _context.Users
            .AsNoTracking()
            .Where(u => !excludedUserIds.Contains(u.Id) && u.Id != DefaultUsers.DummyUserId)
            .ToListAsync(cancellationToken);

        // STEP 2 => MAP IN MEMORY
        var result = users.Select(u => new SuggestedFriendDto
        {
            UserId = u.Id,
            FullName = u.FullName,
            ImageName = u.ImageName,

            IsPending = pendingRequestsIds.Contains(u.Id),

            MutualFriendsCount =
                CalculateMutualFriendsCount(
                    u.Id,
                    currentUserFriendsIds,
                    allFriendships)
        })
        .OrderBy(_ => Random.Shared.Next())
        .Take(size > 0 ? size : 5)
        .ToList();

        return result;
    }

    public async Task<IEnumerable<FriendRequestDto>>
    GetRecivedFriendRequestsAsync(
        string userId,
        List<Friendship> allFriendships,
        CancellationToken cancellationToken = default)
    {
        var currentUserFriendsIds =
            GetFriendsOfUser(userId, allFriendships)
            .ToHashSet();

        // STEP 1 => LOAD REQUESTS
        var requests = await _context.FriendshipRequests
            .AsNoTracking()
            .Include(r => r.Sender)
            .Where(r =>
                r.ReciverId == userId &&
                r.Status == Pending)
            .ToListAsync(cancellationToken);

        // STEP 2 => MAP IN MEMORY
        var result = requests.Select(r => new FriendRequestDto
        {
            RequestId = r.Id,

            UserId = r.SenderId,

            FullName = r.Sender.FullName,

            ImageName = r.Sender.ImageName,

            MutualFriendsCount =
                CalculateMutualFriendsCount(
                    r.SenderId,
                    currentUserFriendsIds,
                    allFriendships)
        })
        .ToList();

        return result;
    }

    public async Task<IEnumerable<FriendRequestDto>>
    GetSentFriendRequestsAsync(
        string userId,
        List<Friendship> allFriendships,
        CancellationToken cancellationToken = default)
    {
        var currentUserFriendsIds =
            GetFriendsOfUser(userId, allFriendships)
            .ToHashSet();

        // STEP 1 => LOAD REQUESTS
        var requests = await _context.FriendshipRequests
            .AsNoTracking()
            .Include(r => r.Reciver)
            .Where(r =>
                r.SenderId == userId &&
                r.Status == Pending)
            .ToListAsync(cancellationToken);

        // STEP 2 => MAP IN MEMORY
        var result = requests.Select(r => new FriendRequestDto
        {
            RequestId = r.Id,

            UserId = r.ReciverId,

            FullName = r.Reciver.FullName,

            ImageName = r.Reciver.ImageName,

            MutualFriendsCount =
                CalculateMutualFriendsCount(
                    r.ReciverId,
                    currentUserFriendsIds,
                    allFriendships)
        })
        .ToList();

        return result;
    }

    public async Task<IEnumerable<FriendCardDto>>
    GetAllFriendsForUserAsync(
        string userId,
        List<Friendship> allFriendships,
        CancellationToken cancellationToken = default)
    {
        var currentUserFriendsIds =
            GetFriendsOfUser(userId, allFriendships)
            .ToHashSet();

        // STEP 1 => LOAD FRIENDSHIPS
        var friendships = await _context.Friendships
            .AsNoTracking()
            .Include(f => f.Sender)
            .Include(f => f.Reciver)
            .Where(f =>
                f.SenderId == userId ||
                f.ReciverId == userId)
            .ToListAsync(cancellationToken);

        // STEP 2 => MAP IN MEMORY
        var result = friendships.Select(f => new FriendCardDto
        {
            UserId =
                f.SenderId == userId
                    ? f.ReciverId
                    : f.SenderId,

            FullName =
                f.SenderId == userId
                    ? f.Reciver.FullName
                    : f.Sender.FullName,

            ImageName =
                f.SenderId == userId
                    ? f.Reciver.ImageName
                    : f.Sender.ImageName,

            MutualFriendsCount =
                CalculateMutualFriendsCount(
                    f.SenderId == userId
                        ? f.ReciverId
                        : f.SenderId,
                    currentUserFriendsIds,
                    allFriendships)
        })
        .ToList();

        return result;
    }

    public async Task<List<Friendship>>
    GetAllFriendshipsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Friendships
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    // =========================================================
    // HELPERS
    // =========================================================
    public List<string> GetFriendsOfUser(
        string userId,
        List<Friendship> friendships)
    {
        return friendships
            .Where(f =>
                f.SenderId == userId ||
                f.ReciverId == userId)

            .Select(f =>
                f.SenderId == userId
                    ? f.ReciverId
                    : f.SenderId)

            .ToList();
    }


    public Task<List<string>> GetFriendsIds(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return _context.Friendships
            .Where(f =>
                f.SenderId == userId ||
                f.ReciverId == userId)

            .Select(f =>
                f.SenderId == userId
                    ? f.ReciverId
                    : f.SenderId)

            .ToListAsync(cancellationToken);
    }


    public int CalculateMutualFriendsCount(
        string targetUserId,
        HashSet<string> currentUserFriendsIds,
        List<Friendship> allFriendships)
    {
        var targetUserFriendsIds =
            GetFriendsOfUser(targetUserId, allFriendships)
            .ToHashSet();

        return currentUserFriendsIds
            .Count(targetUserFriendsIds.Contains);
    }

    // adding and removing follow here ; to prevent circular service calling exception
    private async Task AddFollowAsync(
string followerId,
string followingId,
CancellationToken cancellationToken = default)
    {
        if (followerId == followingId)
            return;

        var followDb = await _context.Follows
            .SingleOrDefaultAsync(x =>

                x.FollowerId == followerId &&
                x.FollowingId == followingId,

                cancellationToken);


        if (followDb == null)
        {
            // follow
            var newFollow = new Follow
            {
                FollowerId = followerId,
                FollowingId = followingId,
                CreatedDate = DateTime.UtcNow
            };

            await _context.Follows
                .AddAsync(newFollow, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

        }
    }


    private async Task RemoveFollowAsync(
   string followerId,
   string followingId,
   CancellationToken cancellationToken = default)
    {
        if (followerId == followingId)
            return;

        var followDb = await _context.Follows
            .SingleOrDefaultAsync(x =>

                x.FollowerId == followerId &&
                x.FollowingId == followingId,

                cancellationToken);


        // unfollow
        if (followDb != null)
        {
            _context.Follows.Remove(followDb);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }



}