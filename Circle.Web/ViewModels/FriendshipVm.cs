namespace Wegoo.Web.ViewModels;

public class FriendshipVm
{
    public IEnumerable<FriendshipRequest> FriendRequests { get; set; } = [];
    public IEnumerable<ApplicationUser> SuggestedFriends { get; set; } = [];
    public IEnumerable<ApplicationUser> AllFriends { get; set; } = [];
}
