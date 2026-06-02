namespace Wegoo.Domain.Entities
{
  // the bridge between user and post
    public class FriendshipRequest : BaseEntity
    {
        [MaxLength(255)]
        public string SenderId { get; set; }

        [MaxLength(255)]
        public string ReciverId { get; set; }

        [MaxLength(30)]
        public string Status { get; set; }

        public ApplicationUser Sender { get; set; }
        public ApplicationUser Reciver { get; set; }
    }
}
