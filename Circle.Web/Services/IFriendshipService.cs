using Wegoo.Domain.DTOs;

namespace Wegoo.Web.Services;

public interface IFriendshipService 
{
    Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);
    public Task ManageFriendshipRequstAsync(int requestId, string newStatus, CancellationToken cancellationToken = default);
    Task RemoveFriendshipAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);

    Task<IEnumerable<SuggestedFriendDto>> GetSuggestedFriendsAsync(string userId, CancellationToken cancellationToken=default);
}
