namespace Wegoo.Web.ViewModels;


public class UserDetailsVM
{
    public ApplicationUser User { get; set; } = default!;
    public List<Post> Posts { get; set; } = [];
    public IEnumerable<FriendImageVm> FrinedsImages { get; set; } = [];
}