namespace Wegoo.Domain.Entities
{
  // the bridge between user and post
    public class Favourite : BaseEntity
    {
        [MaxLength(255)]
        public string UserId { get; set; }
        public int PostId { get; set; }

        public Post Post { get; set; }
        public ApplicationUser User { get; set; }
    }
}
