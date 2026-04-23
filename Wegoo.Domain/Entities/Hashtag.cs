namespace Wegoo.Domain.Entities
{
  // the bridge between user and post
    public class Hashtag : BaseEntity
    {
        public string Title { get; set; }
      
        public int Count { get; set; }

        public List<PostHashtag> postHashtags { get; set; } = [];

    }
}
