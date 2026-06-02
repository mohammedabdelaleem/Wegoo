namespace Wegoo.Domain.Entities
{
  // the bridge between user and post
    public class Friendship : BaseEntity
    {
        [MaxLength(255)]
        public string SenderId { get; set; }

        [MaxLength(255)]
        public string ReciverId { get; set; }

        public ApplicationUser Sender { get; set; }
        public ApplicationUser Reciver { get; set; }
    }
}
