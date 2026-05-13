using AspNetCoreGeneratedDocument;
using Mapster;
using System.Threading.Tasks;
using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Persistance;
using static Wegoo.Utilities.Abstractions.Consts.SharedData.FriendshipRequestStatus;


namespace Wegoo.Web.Services;

public class FriendshipService(AppDbContext context) : IFriendshipService
{
    private readonly AppDbContext _context = context;

    public async Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default)
    {
        // check not the same user
        if (string.IsNullOrWhiteSpace(senderId) || string.IsNullOrWhiteSpace(reciverId) || senderId == reciverId)
            return false;

        //check users exists 
        //var senderExists = await _context.Users.AnyAsync(u => u.Id == senderId);
        //var reciverExists = await _context.Users.AnyAsync(u => u.Id == reciverId);
        //if (!senderExists || !reciverExists)
        //return false;

        var usersExist = await _context.Users
       .Where(u => u.Id == senderId || u.Id == reciverId)
       .CountAsync(cancellationToken);

        if (usersExist != 2)
            return false;

        // already Friends
        var alreadyFriends = await _context.Friendships
         .AnyAsync(f =>
             (f.SenderId == senderId &&
              f.ReciverId == reciverId) ||

             (f.SenderId == reciverId &&
              f.ReciverId == senderId),
              cancellationToken);

        if (alreadyFriends)
            return false;

        //request already Exists
        var requestExists = await _context.FriendshipRequests
       .AnyAsync(r =>
           (
               r.SenderId == senderId &&
               r.ReciverId == reciverId
           ) ||
           (
               r.SenderId == reciverId &&
               r.ReciverId == senderId
           ),
           cancellationToken);

        if (requestExists)
            return false;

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

    public async Task ManageFriendshipRequstAsync(
    int requestId,
    string newStatus,
    CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var friendshipRequest = await _context.FriendshipRequests
                .SingleOrDefaultAsync(x =>
                    x.Id == requestId &&
                    x.Status == Pending,
                    cancellationToken);

            if (friendshipRequest == null)
                return;

            // accept request
            if (newStatus == Accepted)
            {
                var alreadyFriends = await _context.Friendships
                    .AnyAsync(x =>

                        (x.SenderId == friendshipRequest.SenderId &&
                         x.ReciverId == friendshipRequest.ReciverId)

                         ||

                        (x.SenderId == friendshipRequest.ReciverId &&
                         x.ReciverId == friendshipRequest.SenderId),

                         cancellationToken);

                if (!alreadyFriends)
                {
                    var newFriendship = new Friendship
                    {
                        SenderId = friendshipRequest.SenderId,
                        ReciverId = friendshipRequest.ReciverId,
                        CreatedDate = DateTime.UtcNow,
                    };

                    await _context.Friendships
                        .AddAsync(newFriendship, cancellationToken);
                }
            }

            friendshipRequest.Status = newStatus;
            friendshipRequest.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
    
    public async Task RemoveFriendshipAsync(string senderId, string reciverId, CancellationToken cancellationToken = default)
    {
        var friendshipDb = await _context.Friendships
                            .SingleOrDefaultAsync(x => (x.SenderId == senderId && x.ReciverId == reciverId), cancellationToken);

        if (friendshipDb != null)
        {
            _context.Friendships.Remove(friendshipDb);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
    
    public async Task<IEnumerable<SuggestedFriendVm>> GetSuggestedFriendsAsync(
     string userId,
     CancellationToken cancellationToken = default)
    {
        // existing friends only
        var excludedUserIds = await _context.Friendships
            .Where(f =>
                f.SenderId == userId ||
                f.ReciverId == userId)
            .Select(f => f.SenderId == userId
                ? f.ReciverId
                : f.SenderId)
            .ToListAsync(cancellationToken);

        excludedUserIds.Add(userId);


        // pending requests
        var pendingRequestsIds = await _context.FriendshipRequests
            .Where(r =>
                (r.SenderId == userId ||
                 r.ReciverId == userId) &&
                 r.Status == Pending)
            .Select(r => r.SenderId == userId
                ? r.ReciverId
                : r.SenderId)
            .ToListAsync(cancellationToken);


        // user friends 
        var currentUserFriendsIds = await GetUserFriendsIdsAsync(userId, cancellationToken);


        var suggestedFriends = await _context.Users
            .AsNoTracking()
            .Where(u => !excludedUserIds.Contains(u.Id))
            .Select(u => new SuggestedFriendVm
            {
                UserId = u.Id,
                FullName = u.FullName,
                ImageName = u.ImageName,

                IsPending = pendingRequestsIds.Contains(u.Id),
                MutualFriendsCount = _context.Friendships
            .Count(f =>

                // suggested user friendships
                (
                    f.SenderId == u.Id &&
                    currentUserFriendsIds.Contains(f.ReciverId)
                )

                ||

                (
                    f.ReciverId == u.Id &&
                    currentUserFriendsIds.Contains(f.SenderId)
                ))
            })
    .Take(30)
    .ToListAsync(cancellationToken);
    
        return suggestedFriends
                .OrderBy(_ => Random.Shared.Next())
                //.Take(6)
                .ToList();
    }

    public async Task<IEnumerable<FriendRequestVm>>
    GetFriendRequestsAsync(
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.FriendshipRequests
            .AsNoTracking()
            .Where(r =>
                r.ReciverId == userId &&
                r.Status == Pending)
            .Select(r => new FriendRequestVm
            {
                RequestId = r.Id,

                UserId = r.Sender.Id,

                FullName = r.Sender.FullName,

                ImageName = r.Sender.ImageName
            })
            .ToListAsync(cancellationToken);
    }


    public async Task<IEnumerable<FriendCardVm>> GetAllFriendsAsync(string userId,CancellationToken cancellationToken = default)
    {
        var friends = await _context.Friendships
            .AsNoTracking()
            .Where(f =>
                f.SenderId == userId ||
                f.ReciverId == userId)
            .Select(f => new FriendCardVm
            {
                UserId = f.SenderId == userId
                    ? f.Reciver.Id
                    : f.Sender.Id,

                FullName = f.SenderId == userId
                    ? f.Reciver.FullName
                    : f.Sender.FullName,

                ImageName = f.SenderId == userId
                    ? f.Reciver.ImageName
                    : f.Sender.ImageName,

                MutualFriendsCount = 0
            })
            .ToListAsync(cancellationToken);

        return friends;
    }
    


    private async Task<IEnumerable<string>> GetUserFriendsIdsAsync(string userId, CancellationToken cancellationToken=default)
    {
        return await _context.Friendships
            .Where(x => x.SenderId == userId || x.ReciverId == userId)
            .Select(x => x.SenderId == userId ? x.ReciverId : x.SenderId)
            .ToListAsync(cancellationToken);
    }

}
