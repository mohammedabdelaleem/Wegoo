namespace Wegoo.Web.ViewModels;

public class FriendCardVm
{
    public string UserId { get; set; } = default!;

    public string FullName { get; set; } = default!;

    public string? ImageName { get; set; }

    public int MutualFriendsCount { get; set; }
}
