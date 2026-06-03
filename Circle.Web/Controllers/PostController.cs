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
using Wegoo.Web.Hubs;
using Wegoo.Web.Services;

namespace Wegoo.Web.Controllers;

[Authorize]
public class PostController(

      IUnitOfWork unitOfWork,
      UserManager<ApplicationUser> userManager,
	  IFileService fileService,
      INotificationService notificationService,
      IHubContext<NotificationsHub> hubContext
      
      ) : BaseController(userManager)
{

    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IFileService _fileService = fileService;
    private readonly INotificationService _notificationService = notificationService;
    private readonly IHubContext<NotificationsHub> _hubContext = hubContext;

    public async Task<IActionResult> GetPostDetails(int postId)
    {
        var post = await _unitOfWork.Post.GetAsync(
            x => x.Id == postId,
            include: q => q
                .Include(p => p.User)
                .Include(p => p.Comments).ThenInclude(c => c.User)
                .Include(p => p.Favourites)
                .Include(p => p.Likes)
        );

        if (post == null)
            return NotFound();



		post.Comments = post.Comments?
	                    .OrderByDescending(c => c.CreatedDate)
	                    .ToList();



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

        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId)!;

        var post = new Post
        {
            Content = postVM.Content,
            UserId = userId,
        };

        // Image
        if (postVM.Image != null && postVM.Image.Length > 0 &&
            postVM.Image.ContentType.Contains("image"))
        {
            post.ImgName = await _fileService.UploadImageAsync(postVM.Image, "Posts", cancellationToken: cancellationToken);
        }

        // Hashtags
        if (!string.IsNullOrEmpty(post.Content))
        {
            var postHashtags = post.Content.GetHashtags();

            var existingTags = await _unitOfWork.Hashtag
                .GetAllAsync(x => postHashtags.Contains(x.Title), cancellationToken: cancellationToken);

            var existingTagsDict = existingTags.ToDictionary(x => x.Title);

            foreach (var hashtag in postHashtags)
            {
                if (!existingTagsDict.TryGetValue(hashtag, out var hashtagDB))
                {
                    hashtagDB = new Hashtag
                    {
                        Title = hashtag,
                        Count = 1
                    };

                    await _unitOfWork.Hashtag.SaveAsync(hashtagDB, user.FullName, cancellationToken);
                    existingTagsDict[hashtag] = hashtagDB;
                }
                else
                {
                    hashtagDB.Count++;
                }

                post.PostHashtags.Add(new PostHashtag
                {
                    Post = post,
                    Hashtag = hashtagDB //You don’t save rows. You describe a graph → EF turns it into SQL.
                });
            }
        }

        //  ONE SAVE ONLY
        await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        var ppp = post;

        return RedirectToAction(nameof(Index), "Home");
    }


    [HttpPost]
    public async Task<IActionResult> RemoveHidePost(int id, CancellationToken cancellationToken = default) // id not post id because of the deleteItem js ajax call
    {
        // if the post owner remove 
        // else only hide

        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

        var post = await _unitOfWork.Post.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

        if (post == null)
            return BadRequest();

        if (post.UserId == userId) // owner : remove
        {
            post.IsDeleted = true;
            await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken);

            // decrease post hashtags
            if (!string.IsNullOrEmpty(post.Content))
            {
                var postHashtags = post.Content.GetHashtags();

                foreach (var hashtag in postHashtags)
                {
                    var hashtagDB = await _unitOfWork.Hashtag.GetAsync(x => x.Title == hashtag, cancellationToken: cancellationToken);
                    if (hashtagDB is not null)
                    {
                        if (hashtagDB.Count == 1)
                        {
                            _unitOfWork.Hashtag.Remove(hashtagDB);
                        }
                        else
                        {
                            hashtagDB.Count--;
                            await _unitOfWork.Hashtag.SaveAsync(hashtagDB, user.FullName, cancellationToken: cancellationToken);
                        } // todo: we need to handle the post counter with this ajax call
                    }
                }


            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            return Ok(new
            {
                success = true,
                action = "deleted",
                message = "Post deleted"
            });
        }
        else // non-owner : hide 
        {
            var exists = await _unitOfWork.HiddenPost.GetAsync(x => x.UserId == userId && x.PostId == id, cancellationToken: cancellationToken);
            if (exists == null)
            {
                exists = new HiddenPost
                {
                    PostId = id,
                    UserId = userId,
                };

                await _unitOfWork.HiddenPost.SaveAsync(exists, user.FullName, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

            }


            return Ok(new
            {
                success = true,
                action = "hidden",
                message = "Post hidden"
            });
        }
    }


    [HttpPost]
    public async Task<IActionResult> TogglePostLike(PostLikeVM postLikeVM, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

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

            await _unitOfWork.Like.SaveAsync(newLike, user.FullName, cancellationToken);
           

            // notificationnnn
            var currentpost = await _unitOfWork.Post.GetAsync(x=>x.Id == postLikeVM.PostId && !x.IsDeleted, cancellationToken: cancellationToken);
        
            var notificationDto = new NewNotificationDto {
                Message = $"{user.FullName} Likes Your Post", 
                RecieverId = currentpost.UserId,
                SenderName=user.FullName,
                SenderImageName = user.ImageName,
                Type = SharedData.NotificationTypes.Like,
            };

            await _notificationService.AddNotification(notificationDto, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            notificationDto.UnReadNotificationCounter = await _notificationService.GetUnReadNotificationCountAsync(currentpost.UserId, cancellationToken);
          
            // trigger notification on event
            await _hubContext.Clients.User(currentpost.UserId)
                  .SendAsync("newNotification", notificationDto, cancellationToken: cancellationToken);
        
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
        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

        var favouriteRecord = await _unitOfWork.Favourite.GetAsync(
            x => x.UserId == userId && x.PostId == postFavouriteVM.PostId, cancellationToken: cancellationToken);

        if (favouriteRecord is not null)
        {
            _unitOfWork.Favourite.Remove(favouriteRecord);
        }
        else
        {

            var newFavouriteRecord = new Favourite
            {
                UserId = userId,
                PostId = postFavouriteVM.PostId,

            };

            await _unitOfWork.Favourite.SaveAsync(newFavouriteRecord, user.FullName, cancellationToken: cancellationToken);
        }
        await _unitOfWork.CompleteAsync(cancellationToken);

        return Ok(new { isFavourite = favouriteRecord == null });
    }

    [HttpPost]
    public async Task<IActionResult> TogglePostVisability(int postId, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

        var post = await _unitOfWork.Post.GetAsync(
            x => x.Id == postId, cancellationToken: cancellationToken);

        if (post is null)
            return BadRequest();

        post.IsPrivate = !post.IsPrivate;

        await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken: cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return Ok(new
        {
            isPrivate = post.IsPrivate,
            message = post.IsPrivate ? "Post is now Private 🔒" : "Post is now Public 🌍"
        });
    }


}
