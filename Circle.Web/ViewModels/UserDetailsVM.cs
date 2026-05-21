namespace Wegoo.Web.ViewModels;


public class UserDetailsVM
{
    public ApplicationUser User { get; set; } = default!;
    public List<Post> Posts { get; set; } = [];
    public IEnumerable<UserImageVm> FrinedsImages { get; set; } = [];
    public IEnumerable<UserImageVm> FollowersImages { get; set; } = [];
    public bool IsFollowing { get; set; }

    public int FollowersCount { get; set; }
    public string FollowersCountDisplay =>
       FollowersCount switch
       {
           0 => "No Followers",
           1 => "1 Followers",
           _ => $"{FollowersCount} Followers"
       };

    public int FollowingsCount { get; set; }

    public string MutualFriendsDisplay =>
   FollowingsCount switch
   {
       0 => "No Followings",
       1 => "1 Followings",
       _ => $"{FollowingsCount} Followings"
   };
}