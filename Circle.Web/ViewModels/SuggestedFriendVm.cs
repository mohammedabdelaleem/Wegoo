namespace Wegoo.Web.ViewModels;

public class SuggestedFriendVm
{
    public string UserId { get; set; }
    public string ImageName { get; set; }
    public string FullName { get; set; }
    public bool IsPending { get; set; }


    //public int FriendsCount { get; set; }
    //public string FriendsCountDisplay => FriendsCount == 0 ? "No Friends" : FriendsCount == 1 ? "1 Friend" : $"{FriendsCount} Friends";

    // working on matual friends like facebook i prefer this 
    public int MutualFriendsCount { get; set; }
    public string MutualFriendsDisplay =>
    MutualFriendsCount switch
    {
        0 => "No mutual friends",
        1 => "1 mutual friend",
        _ => $"{MutualFriendsCount} mutual friends"
    };
}

