using Microsoft.EntityFrameworkCore;
using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Persistance;

namespace Wegoo.Infrastructure.Services;

public class FollowService(AppDbContext context, IFriendshipService friendshipService):IFollowService
{
    private readonly AppDbContext _context = context;
    private readonly IFriendshipService _friendshipService = friendshipService;

    public async Task<bool> ToggleFollowAsync(
    string followerId,
    string followingId,
    CancellationToken cancellationToken = default)
    {
        if (followerId == followingId)
            return false;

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

            return false;
        }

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

        return true;
    }




    public async Task<IEnumerable<FollowUserDto>>
    GetFollowersAsync(
    string userId,
    List<Friendship> allFriendships,
    CancellationToken cancellationToken = default)
    {
        var currentUserFriendsIds =
            _friendshipService.GetFriendsOfUser(userId, allFriendships)
            .ToHashSet();

        var followers = await _context.Follows
            .AsNoTracking()
            .Include(x => x.Follower)
            .Where(x => x.FollowingId == userId)
            .ToListAsync(cancellationToken);

        return followers.Select(x => new FollowUserDto
        {
            UserId = x.FollowerId,

            FullName = x.Follower.FullName,

            ImageName = x.Follower.ImageName,

            MutualFriendsCount =
                _friendshipService.CalculateMutualFriendsCount(
                    x.FollowerId,
                    currentUserFriendsIds,
                    allFriendships)
        });
    }

    public async Task<IEnumerable<FollowUserDto>>
GetFollowingAsync(
    string userId,
    List<Friendship> allFriendships,
    CancellationToken cancellationToken = default)
    {
        var currentUserFriendsIds =
            _friendshipService.GetFriendsOfUser(userId, allFriendships)
            .ToHashSet();

        var following = await _context.Follows
            .AsNoTracking()
            .Include(x => x.Following)
            .Where(x => x.FollowerId == userId)
            .ToListAsync(cancellationToken);

        return following.Select(x => new FollowUserDto
        {
            UserId = x.FollowingId,

            FullName = x.Following.FullName,

            ImageName = x.Following.ImageName,

            MutualFriendsCount =
                _friendshipService.CalculateMutualFriendsCount(
                    x.FollowingId,
                    currentUserFriendsIds,
                    allFriendships)
        });
    }

    public async Task<int> GetFollowersCountAsync(
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .CountAsync(x =>
                x.FollowingId == userId,
                cancellationToken);
    }

    public async Task<int> GetFollowingCountAsync(
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .CountAsync(x =>
                x.FollowerId == userId,
                cancellationToken);
    }

    public async Task<bool> IsFollowingAsync(
    string currentUserId,
    string targetUserId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Follows
            .AnyAsync(x =>

                x.FollowerId == currentUserId &&
                x.FollowingId == targetUserId,

                cancellationToken);
    }
}
