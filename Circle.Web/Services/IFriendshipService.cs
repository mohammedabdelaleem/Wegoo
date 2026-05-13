using Wegoo.Domain.DTOs;

namespace Wegoo.Web.Services;

public interface IFriendshipService 
{
    Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);
    public Task ManageFriendshipRequstAsync(int requestId, string newStatus, CancellationToken cancellationToken = default);
    Task RemoveFriendshipAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);

    Task<IEnumerable<SuggestedFriendVm>> GetSuggestedFriendsAsync(string userId, CancellationToken cancellationToken=default);
    //Task<IEnumerable<FriendshipRequest>> GetSentFriendshipRequestAsync(string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<FriendCardVm>> GetAllFriendsAsync(string userId, CancellationToken cancellationToken = default);

    Task<IEnumerable<FriendRequestVm>> GetFriendRequestsAsync(
    string userId,
    CancellationToken cancellationToken = default);
}
