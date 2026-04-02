using Microsoft.AspNetCore.Authorization;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.ViewModels;

namespace Circle.Web.Controllers
{

  [Authorize]
    public class HomeController(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager,
    IFileService fileService) : Controller
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IFileService _fileService = fileService;

        public async Task<IActionResult> Index()
        {

         var posts = await _unitOfWork.Post.GetAllAsync(
           include:q=>q.Include(x=>x.User)
                       .Include(x=>x.Likes), 
           orderByExpression:x=>x.CreatedDate,order: SharedData.OrderBy.Descending);
            return View(posts);
        }


    [HttpPost]
    public async Task<IActionResult> CreatePost(PostVM postVM, CancellationToken cancellationToken=default)
    {
      if(postVM.Content is null && postVM.Image is null)
      {

        TempData["error"] = "At least provide Content 🤚";

        var posts = await _unitOfWork.Post.GetAllAsync(include: q => q.Include(x => x.User),
              orderByExpression: x => x.CreatedDate, order: SharedData.OrderBy.Descending,cancellationToken:cancellationToken);

        return RedirectToAction(nameof(Index),posts);
      }

      var userId = User.GetUserId()!;
      //var user = await _userManager.FindByIdAsync(userId)!;

      var post = new Post
      {
        Content = postVM.Content,
        UserId = userId,
      };
      // CreatedDate , CreatedBy at save method

      // ImgName
      if (postVM.Image != null && postVM.Image.Length > 0)
      {
        if (postVM.Image.ContentType.Contains("image"))
        {
          post.ImgName = await _fileService.UploadImageAsync(postVM.Image, "Posts", cancellationToken: cancellationToken);

        }
      }
      await _unitOfWork.Post.SaveAsync(post,userId,cancellationToken);
      await _unitOfWork.CompleteAsync(cancellationToken);
      return RedirectToAction(nameof(Index));
    }



    [HttpPost]
    public async Task<IActionResult> TogglePostLike(PostLikeVM postLikeVM, CancellationToken cancellationToken = default)
    {
      var userId = User.GetUserId()!;

      var like = await _unitOfWork.Like.GetAsync(l => l.UserId == userId && l.PostId == postLikeVM.PostId, cancellationToken: cancellationToken);

      if (like is not null)
      {
        _unitOfWork.Like.Remove(like);
      }
      else
      {

        var newLike = new Like
        {
          PostId = postLikeVM.PostId,
          UserId = userId,

        };

        await _unitOfWork.Like.SaveAsync(newLike, userId, cancellationToken);
      }

      await _unitOfWork.CompleteAsync(cancellationToken);

      var post = await _unitOfWork.Post.GetAsync(x => x.Id == postLikeVM.PostId
      ,
       include: q => q.Include(x => x.Likes)
      , cancellationToken: cancellationToken);
      return PartialView("_LikeAction", post);
    }



    public IActionResult NotFound() => View("~/Views/Shared/NotFound.cshtml");
  }
}
