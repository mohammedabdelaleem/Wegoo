
namespace Wegoo.Web.ViewModels;

public class UserStoriesVM
{
	public string UserId { get; set; } // key
	public ApplicationUser User { get; set; }
	public List<Story> Stories { get; set; } // group
}