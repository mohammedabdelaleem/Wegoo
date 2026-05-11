using AspNetCoreGeneratedDocument;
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
    public async Task<IEnumerable<SuggestedFriendDto>> GetSuggestedFriendsAsync(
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


        var suggestedFriends = await _context.Users
            .AsNoTracking()
            .Where(u => !excludedUserIds.Contains(u.Id))
            .Select(u => new SuggestedFriendDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                ImageName = u.ImageName,

                FriendsCount = _context.Friendships.Count(f =>
                    f.SenderId == u.Id ||
                    f.ReciverId == u.Id),

                IsPending = pendingRequestsIds.Contains(u.Id)
            })
            .Take(50)
            .ToListAsync(cancellationToken);

        var suggestedfriendsss = suggestedFriends.Where(x=>x.IsPending).ToList(); 



        return suggestedFriends
            .OrderBy(_ => Random.Shared.Next())
            .Take(6);
    }
}
