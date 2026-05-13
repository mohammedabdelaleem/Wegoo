namespace Wegoo.Web.ViewModels;

public class FriendRequestVm
{
    public int RequestId { get; set; }

    public string UserId { get; set; } = default!;

    public string FullName { get; set; } = default!;

    public string? ImageName { get; set; }
}