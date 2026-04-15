using System.ComponentModel.DataAnnotations;

namespace Wegoo.Web.ViewModels
{
  public class PostVM
  {
    //[Required(ErrorMessage = "Post content is required")]
    public string? Content { get; set; } = string.Empty;

    public IFormFile? Image { get; set; }
  }
}