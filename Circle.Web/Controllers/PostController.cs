using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.SignalR;
using NuGet.Protocol.Plugins;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities;
using Wegoo.Infrastructure.Repository;
using Wegoo.Utilities.Extensions;
using Wegoo.Infrastructure.Hubs;
using Wegoo.Infrastructure.Services;
using Mapster;

namespace Wegoo.Web.Controllers;

[Authorize]
public class PostController(

      IUnitOfWork unitOfWork,
      IPostService postService,
      UserManager<ApplicationUser> userManager,
      IFileService fileService,
      INotificationService notificationService
        ) : BaseController(userManager)
{

    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPostService _postService = postService;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    //private readonly IFileService _fileService = fileService;
    private readonly INotificationService _notificationService = notificationService;


    [HttpGet]
    public async Task<IActionResult> GetPostDetails(int postId)
    {
        var post = await _postService.GetPostDetailsAsync(postId);

        if (post.Id == 0)
            return NotFound();


        var html = await this.RenderViewAsync(
            "_SinglePost",
            post,
            true,
            new ViewDataDictionary(ViewData)
            {
                ["IsModal"] = true
            });

        return Json(new
        {
            html,
            userFullName = post.User.FullName
        });
    }


    [HttpPost]
    public async Task<IActionResult> CreatePost(PostVM postVM, CancellationToken cancellationToken = default)
    {
        if (postVM.Content is null && postVM.Image is null)
        {
            TempData["error"] = "At least provide Post Content 🤚";
            return RedirectToAction(nameof(Index), "Home");
        }

        var postdto = new PostDto
        {
            Content = postVM.Content,
            Image = postVM.Image,
        };

        var user = CurrentUser;

        await _postService.CreatePostAsync(postdto, user, cancellationToken);

        return RedirectToAction(nameof(Index), "Home");
    }


    [HttpPost]
    public async Task<IActionResult> RemoveHidePost(int id, CancellationToken cancellationToken = default) // id not post id because of the deleteItem js ajax call
    {
        // if the post owner remove 
        // else only hide

        var user = CurrentUser;

        var action = await _postService.RemoveHidePostAsync(id, user, cancellationToken);

        if (action == SharedData.enPostActions.Delete)
        {
            return Ok(new
            {
                success = true,
                action = "deleted",
                message = "Post deleted"
            });
        }

        else if (action == SharedData.enPostActions.Hide)// non-owner : hide 
        {

            return Ok(new
            {
                success = true,
                action = "hidden",
                message = "Post hidden"
            });
        }
        else
        {
            return BadRequest();
        }
    }


    [HttpPost]
    public async Task<IActionResult> TogglePostLike(PostLikeVM postLikeVM, CancellationToken cancellationToken = default)
    {
       // 8f6b2a34 - 0b19 - 4b27 - 91d0 - ec4f74f1a29c
       // 019e9d81 - ce11 - 766d - ad67 - 5ea30f377902
        var user = CurrentUser;

        var result = await _postService.TogglePostLikeAsync(postLikeVM.Adapt<PostLikeDto>(), user, cancellationToken);

        if (result.SendNotification)
        {
            // notificationn
            var userDto = new UserNotificationDto { UserId = user.Id, FullName = user.FullName, ImageName = user.ImageName };
            await _notificationService.SendNotificationAsync(userDto, postLikeVM.PostId, cancellationToken);

        }

        var post = await _unitOfWork.Post.GetAsync(x => x.Id == postLikeVM.PostId
        ,
         include: q => q.Include(x => x.Likes)
        , cancellationToken: cancellationToken);
        return PartialView("_LikeAction", post);
    }

    [HttpPost]
    public async Task<IActionResult> TogglePostFavourite(PostFavouriteVM postFavouriteVM, CancellationToken cancellationToken = default)
    {
        var user = CurrentUser;

        bool isFavourite = await _postService.TogglePostFavouriteAsync(postFavouriteVM.PostId, user, cancellationToken);

        return Ok(new { isFavourite });
    }

    [HttpPost]
    public async Task<IActionResult> TogglePostVisability(int postId, CancellationToken cancellationToken = default)
    {
        var user = CurrentUser;

        var result = await _postService.TogglePostVisabilityAsync(postId, user, cancellationToken);

        if (result == SharedData.enPostActions.None)
            return BadRequest();

        return Ok(new
        {
            isPrivate = result,
            message = result == SharedData.enPostActions.Private ? "Post is now Private 🔒" : "Post is now Public 🌍"
        });
    }


}
