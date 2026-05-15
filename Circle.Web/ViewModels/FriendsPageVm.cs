namespace Wegoo.Web.ViewModels;

public class FriendsPageVm
{
    public IEnumerable<FriendCardVm> AllFriends { get; set; }
        = [];

    public IEnumerable<SuggestedFriendVm> SuggestedFriends { get; set; }
        = [];

    public IEnumerable<FriendRequestVm> RecivedFriendRequests { get; set; }
        = [];

    public IEnumerable<FriendRequestVm> SentFriendRequests { get; set; }
        = [];
}