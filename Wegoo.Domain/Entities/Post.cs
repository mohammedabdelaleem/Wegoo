using System.ComponentModel.DataAnnotations.Schema;

namespace Wegoo.Domain.Entities
{
	public class Post : BaseEntity
	{
		// id 
		// created by 
		// created at
		// updated by 
		// updated at

		public string? Content { get; set; }
		public string? ImgName { get; set; }
		public int NrOfReports { get; set; }// >= 5 hide from the timeline
		public bool IsPrivate { get; set; } // we can make an enum {only me, friends, all}
		public bool IsDeleted { get; set; }

		[ForeignKey("User")]
        [MaxLength(255)]
        public string UserId { get; set; }
		public ApplicationUser User { get; set; }

		public List<Comment> Comments { get; set; } = [];

		public List<Like> Likes { get; set; } = [];
		public List<Favourite> Favourites { get; set; } = [];

		public List<Report> Reports { get; set; } = [];
        public List<PostHashtag> PostHashtags { get; set; } = [];



    }
}
