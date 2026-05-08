namespace Wegoo.Web.ViewModels
{
    public class HomeVM
    {
    public List<Post> Posts { get; set; } = [];
        //public CommentVM CommentVM { get; set; } = new();
        public List<UserStoriesVM> Stories { get; set; } = [];

        public bool ShowCreateFirstPost { get; set; } = true;
    }
}
