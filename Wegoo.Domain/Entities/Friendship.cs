namespace Wegoo.Domain.Entities
{
  // the bridge between user and post
    public class Friendship : BaseEntity
    {
        public string SenderId { get; set; }
        public string ReciverId { get; set; }

        public ApplicationUser Sender { get; set; }
        public ApplicationUser Reciver { get; set; }
    }
}
