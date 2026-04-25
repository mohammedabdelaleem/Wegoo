
using Microsoft.AspNetCore.Identity;

namespace Wegoo.Domain.Entities;

public class ApplicationUser : IdentityUser
{
	public ApplicationUser()
	{
		Id = Guid.CreateVersion7().ToString();
		ConcurrencyStamp = Guid.CreateVersion7().ToString();
	}
	[Required, MaxLength(300)]
	[Display(Name = "Full Name")]
	public string FullName { get; set; } = string.Empty;


	[Display(Name = "Image Name")]
	public string ImageName { get; set; } = string.Empty;

	public bool IsDisabled { get; set; }

	public DateTime CreatedAt { get; set; }

	[Required]
	[Display(Name ="Biography")]
	public string Bio {  get; set; }

	public ICollection<Post> Posts { get; set; } = [];
	public List<Comment> Comments { get; set; } = [];

	public List<Like> Likes { get; set; } = [];
	public List<Favourite> Favourites { get; set; } = [];
	public List<Report> Reports { get; set; } = [];

	public List<Story> Stories { get; set; } = [];

}
