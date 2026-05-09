namespace Wegoo.Web.Services;

public interface IFrindshipService 
{
    Task<bool> SendFriendRequestAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);
    public Task ManageFriendshipRequstAsync(int requestId, string newStatus, CancellationToken cancellationToken = default);
    Task RemoveFriendshipAsync(string senderId, string reciverId, CancellationToken cancellationToken = default);

    Task<IEnumerable<SuggestedFriendsVm>> GetSuggestedFriendsAsync(string userId, CancellationToken cancellationToken=default);
}
