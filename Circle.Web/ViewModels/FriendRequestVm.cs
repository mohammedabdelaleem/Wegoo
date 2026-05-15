namespace Wegoo.Web.ViewModels;

public class FriendRequestVm
{
    public int RequestId { get; set; }

    public string UserId { get; set; } = default!;

    public string FullName { get; set; } = default!;

    public string? ImageName { get; set; }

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