using Wegoo.Domain.DTOs;

namespace Wegoo.Infrastructure.Services;

public interface IFriendshipService
{
    Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);
    public Task<FriendshipRequest> ManageFriendshipRequstAsync(int requestId, string newStatus, CancellationToken cancellationToken = default);
    Task RemoveFriendshipAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);

    Task<IEnumerable<SuggestedFriendDto>> GetSuggestedFriendsAsync(string userId, int size, List<Friendship> allFriendships, CancellationToken cancellationToken = default);
    Task<IEnumerable<FriendCardDto>> GetAllFriendsForUserAsync(string userId, List<Friendship> allFriendships, CancellationToken cancellationToken = default);

    Task<IEnumerable<FriendRequestDto>> GetSentFriendRequestsAsync(
    string userId,
    List<Friendship> allFriendships,
    CancellationToken cancellationToken = default);

    Task<IEnumerable<FriendRequestDto>> GetRecivedFriendRequestsAsync(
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

    Task<List<string>> GetFriendsIds(
        string userId,
        CancellationToken cancellationToken = default);



}
