using System.ComponentModel.DataAnnotations.Schema;

namespace Wegoo.Domain.Entities
{
	public class Story : BaseEntity
	{
	
		public string? ImgName { get; set; }
		
		[ForeignKey("User")]
        [MaxLength(255)]
        public string UserId { get; set; }
		public ApplicationUser User { get; set; }

		// todo: we can make story has likes and favourites and comments exactly like post : not now
	}
}
