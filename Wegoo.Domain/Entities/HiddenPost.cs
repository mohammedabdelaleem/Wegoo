using System.ComponentModel.DataAnnotations.Schema;

namespace Wegoo.Domain.Entities
{
	public class HiddenPost : BaseEntity
	{
		public string UserId { get; set; }
		public int PostId { get; set; }
	}
}
