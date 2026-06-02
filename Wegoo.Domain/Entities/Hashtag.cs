namespace Wegoo.Domain.Entities
{
  // the bridge between user and post
    public class Hashtag : BaseEntity
    {

        [MaxLength(255)]
        public string Title { get; set; }
      
        public int Count { get; set; }

        public List<PostHashtag> PostHashtags { get; set; } = [];

    }
}
