
using AspNetCoreGeneratedDocument;
using Wegoo.Infrastructure.Persistance;
using static Wegoo.Utilities.Abstractions.Consts.SharedData.FriendshipRequestStatus;


namespace Wegoo.Web.Services;

public class FrindshipService(AppDbContext context) : IFrindshipService
{
    private readonly AppDbContext _context = context;

    public async Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default)
    {
        // check not the same user
        if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(reciverId))
            return false;


        if (senderId == reciverId)
            return false;

        //check users exists 
        var senderExists = await _context.Users.AnyAsync(u => u.Id == senderId);
        var reciverExists = await _context.Users.AnyAsync(u => u.Id == reciverId);

        if (!senderExists || !reciverExists)
            return false;

        //create new friend request with pending status
        var newFriendRequest = new FriendshipRequest
        {
            SenderId = senderId,
            ReciverId = reciverId,
            Status = Pending,
            CreatedDate = DateTime.UtcNow
        };

        await _context.FriendshipRequests.AddAsync(newFriendRequest, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return true;

    }

    public async Task ManageFriendshipRequstAsync(int requestId, string newStatus, CancellationToken cancellationToken = default)
    {
        var friendshipRequest = await _context.FriendshipRequests
                   .SingleOrDefaultAsync(x => (x.Id == requestId) && x.Status == Pending, cancellationToken);

        if (friendshipRequest != null)
        {

            if (newStatus == Accepted) // make new freindship record
            {

                if (await _context.Friendships.AnyAsync(x => x.SenderId == friendshipRequest.SenderId && x.ReciverId == friendshipRequest.ReciverId, cancellationToken))
                    return;

                var newFriendship = new Friendship
                {
                    SenderId = friendshipRequest.SenderId,
                    ReciverId = friendshipRequest.ReciverId,
                    CreatedDate = DateTime.UtcNow,
                };

                await _context.Friendships.AddAsync(newFriendship, cancellationToken);
            }

            friendshipRequest.Status = newStatus;
            friendshipRequest.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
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

    public async Task<IEnumerable<SuggestedFriendsVm>> GetSuggestedFriendsAsync(string userId, CancellationToken cancellationToken = default)
    {
        // current user frinds  
        var userFriendsIds = await _context.Friendships.Where(
            x =>
                  x.SenderId == userId ||
                  x.ReciverId == userId
            )
            .Select(x => x.SenderId == userId ? x.ReciverId : x.SenderId)
            .ToListAsync(cancellationToken);


        // pending request from/to this user 
        var pendingRequests = await _context.FriendshipRequests.Where(
                x => (x.SenderId == userId || x.ReciverId == userId) && x.Status == Pending)
                .Select(x => x.SenderId == userId ? x.ReciverId : x.SenderId)
            .ToListAsync(cancellationToken);


        // todo: i need to apply graphs in future ISA
        // suggested friends 
        var suggestedFriends = await _context.Users
    .AsNoTracking()
    .Where(u =>
        u.Id != userId &&
        !userFriendsIds.Contains(u.Id) &&
        !pendingRequests.Contains(u.Id))
    .Select(u => new SuggestedFriendsVm
    {
        UserId = u.Id,
        FullName = u.FullName,
        ImageName = u.ImageName,

        FriendsCount =
            _context.Friendships.Count(f =>
                f.SenderId == u.Id ||
                f.ReciverId == u.Id)
    })
    .OrderBy(x => Guid.NewGuid())
    .Take(6)
    .ToListAsync(cancellationToken);

        return suggestedFriends;
    }
}
