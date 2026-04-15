using System.ComponentModel.DataAnnotations;

namespace Wegoo.Web.ViewModels
{
	public class StoryItemVM
	{
		public string UserId { get; set; }
		public string UserName { get; set; }
		public string UserImage { get; set; }

		public string StoryImage { get; set; }
		public DateTime CreatedDate { get; set; }
	}
}