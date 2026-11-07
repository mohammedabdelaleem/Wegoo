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
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Web.Controllers;

[Authorize]
public class PostController(

      IUnitOfWork unitOfWork,
      IPostService postService,
      UserManager<ApplicationUser> userManager,
      INotificationService notificationService
        ) : BaseController(userManager)
{

    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPostService _postService = postService;
    //private readonly UserManager<ApplicationUser> _userManager = userManager;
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
        if (string.IsNullOrWhiteSpace(postVM.Content) && postVM.Image is null)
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

      var result = await _postService.CreatePostAsync(postdto, user, cancellationToken);

        if (result.SendNotification)
        {
            // notificationn
            var notificationDto = new NotificationDto
            {
                //RecieverId = user.Id,
                SenderId= user.Id,
                SenderFullName = user.FullName,
                SenderImageName = user.ImageName,
                CreateAt = DateTime.UtcNow,
                Type = NotificationTypes.NewPost,
                Message = _notificationService.GenerateMessage(NotificationTypes.NewPost),
                PostId = Convert.ToInt32(result.Data),
            };

            await _notificationService.SendNotificationIntoFriendsAsync(user.Id,notificationDto, cancellationToken);

        }

        return Ok(new
        {
            success = true,
            postId = result.Data,
            content = postVM.Content,
            imgName = result.ImgName,

            userId = user.Id,
            userFullName = user.FullName,
            userImageName = user.ImageName,
            createdDate = DateTime.UtcNow.ToString("o"),

            isPrivate = false,
            commentsCount = 0,
            isFavourite = false
        });
    }


    [HttpGet]
    public async Task<IActionResult> GetPostForEdit(
     int postId,
     CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();

        var post = await _unitOfWork.Post.GetAsync(
            x => x.Id == postId &&
                 x.UserId == userId,
            cancellationToken: cancellationToken);

        if (post is null)
            return NotFound();

        return Ok(new
        {
            postId = post.Id,
            content = post.Content,
            imgName = post.ImgName
        });
    }


    [HttpPost]
    public async Task<IActionResult> EditPost(
    EditPostDto dto,
    CancellationToken cancellationToken = default)
    {
        var user = CurrentUser;

        var result = await _postService.EditPostAsync(
    dto,
    user!,
    cancellationToken);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);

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

        var user = CurrentUser;
        var userCardDto = new UserCardDto { UserId=user.Id , FullName = user.FullName, ImageName=user.ImageName};
        var result = await _postService.TogglePostLikeAsync(postLikeVM.Adapt<PostLikeDto>(), userCardDto, cancellationToken);

        if (result.SendNotification)
        {
            // notificationn
            var notificationDto = new NotificationDto { 
                RecieverId = postLikeVM.PostUserId,
                SenderId = user.Id,
                SenderFullName = user.FullName,
                SenderImageName = user.ImageName,
                CreateAt=DateTime.UtcNow,
                Type = NotificationTypes.Like,
                Message = _notificationService.GenerateMessage(NotificationTypes.Like),
                PostId = postLikeVM.PostId,
            };

            await _notificationService.SendNotificationAsync(notificationDto, cancellationToken);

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

        if (isFavourite && (postFavouriteVM.PostUserId != user.Id))
        {
            // notificationn
            var notificationDto = new NotificationDto
            {
                RecieverId = postFavouriteVM.PostUserId,
                SenderId = user.Id,
                SenderFullName = user.FullName,
                SenderImageName = user.ImageName,
                CreateAt = DateTime.UtcNow,
                Type = NotificationTypes.Favourite,
                Message = _notificationService.GenerateMessage(NotificationTypes.Favourite),
                PostId = postFavouriteVM.PostId,
            };

            await _notificationService.SendNotificationAsync(notificationDto, cancellationToken);

        }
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
