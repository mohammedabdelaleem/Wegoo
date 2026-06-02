using Wegoo.Domain.DTOs;

namespace Wegoo.Web.Services;

public interface IFriendshipService
{
    Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);
    public Task ManageFriendshipRequstAsync(int requestId, string newStatus, CancellationToken cancellationToken = default);
    Task RemoveFriendshipAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);

    Task<IEnumerable<SuggestedFriendVm>> GetSuggestedFriendsAsync(string userId, int size, List<Friendship> allFriendships, CancellationToken cancellationToken = default);
    Task<IEnumerable<FriendCardVm>> GetAllFriendsForUserAsync(string userId, List<Friendship> allFriendships, CancellationToken cancellationToken = default);

    Task<IEnumerable<FriendRequestVm>> GetSentFriendRequestsAsync(
    string userId,
    List<Friendship> allFriendships,
    CancellationToken cancellationToken = default);

    Task<IEnumerable<FriendRequestVm>> GetRecivedFriendRequestsAsync(
    string userId,
    List<Friendship> allFriendships,
    CancellationToken cancellationToken = default);

    Task<List<Friendship>> GetAllFriendshipsAsync(
    CancellationToken cancellationToken);

    List<string> GetFriendsOfUser(
        string userId,
        List<Friendship> friendships);

    int CalculateMutualFriendsCount(
        string targetUserId,
        HashSet<string> currentUserFriendsIds,
        List<Friendship> allFriendships);



 
}
