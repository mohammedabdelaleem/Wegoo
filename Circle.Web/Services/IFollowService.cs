namespace Wegoo.Web.Services;

public interface IFollowService
{
    Task<bool> ToggleFollowAsync(
    string followerId,
    string followingId,
    CancellationToken cancellationToken = default);

    Task<IEnumerable<FollowUserVm>> GetFollowersAsync(
        string userId,
        List<Friendship> allFriendships,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<FollowUserVm>> GetFollowingAsync(
        string userId,
        List<Friendship> allFriendships,
        CancellationToken cancellationToken = default);

    Task<int> GetFollowersCountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> GetFollowingCountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsFollowingAsync(
        string currentUserId,
        string targetUserId,
        CancellationToken cancellationToken = default);

//    Task AddFollowAsync(
//string followerId,
//string followingId,
//CancellationToken cancellationToken = default);

//    Task RemoveFollowAsync(
// string followerId,
// string followingId,
// CancellationToken cancellationToken = default);
}
