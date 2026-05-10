using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Web.Controllers;

[Authorize]
public class CommentController(
      IUnitOfWork unitOfWork,
      UserManager<ApplicationUser> userManager) : BaseController(userManager)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    //private readonly IFileService _fileService = fileService;



    [HttpPost]
    public async Task<IActionResult> AddComment(CommentVM commentVM, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

        var comment = new Comment
        {
            Content = commentVM.Content,
            PostId = commentVM.PostId,
            UserId = userId,
            User = user,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Comment.SaveAsync(comment, user.FullName, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return PartialView("_SingleComment", comment);
    }

    public async Task<IActionResult> GetPostComments(int postId, CancellationToken cancellationToken)
    {
        var comments = await _unitOfWork.Comment.GetAllAsync(
             c => c.PostId == postId,
            include: q => q.Include(x => x.User),
            orderByExpression: x => x.CreatedDate,
            order: SharedData.OrderBy.Descending,
            cancellationToken: cancellationToken
        );

        return PartialView("_CommentsList", comments);
    }


    [HttpGet]
    public async Task<IActionResult> GetRecentComments(int postId, CancellationToken cancellationToken) // handling using js 'caching not server side again'
    {
        var last3Comments = await _unitOfWork.Comment
            .GetAllAsync(c => c.PostId == postId, 
                         include: q => q.Include(x => x.User),
                         orderByExpression: x => x.CreatedDate, 
                         order: SharedData.OrderBy.Descending,
                         size:3,
                         cancellationToken:cancellationToken);

        
        return PartialView("_CommentsList", last3Comments);
    }


    [HttpPost]
    public async Task<IActionResult> RemovePostComment(int commentId, CancellationToken cancellationToken = default)
    {

        var commentDb = await _unitOfWork.Comment.GetAsync(x => x.Id == commentId, cancellationToken: cancellationToken);

        if (commentDb is not null)
        {
            // get post before removing the comment 
            var postWithComments = await _unitOfWork.Post.GetAsync(
                        x => x.Id == commentDb.PostId,
                        include: q => q
                            .Include(x => x.Comments)
                            .ThenInclude(c => c.User),
                        cancellationToken: cancellationToken);

            if (postWithComments == null)
                return BadRequest();


            _unitOfWork.Comment.Remove(commentDb);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return PartialView("_CommentsPostContainer", postWithComments);
        }
        else
        {
            //var posts = await _unitOfWork.Post.GetAllAsync(include: q => q.Include(x => x.User),
            //		 orderByExpression: x => x.CreatedDate, order: SharedData.OrderBy.Descending, cancellationToken: cancellationToken);
            //var homeVm = new HomeVM { Posts = posts };

            return RedirectToAction(nameof(Index),controllerName:"Home");
        }


    }


    public async Task<ActionResult<int>> GetPostCommentCountAsync(int postId, CancellationToken cancellationToken = default) =>
         await _unitOfWork.Comment.CountAsync(x => x.PostId == postId, cancellationToken: cancellationToken);


}
