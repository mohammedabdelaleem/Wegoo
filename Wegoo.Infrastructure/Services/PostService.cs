using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;
using Wegoo.Infrastructure.Repository;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Infrastructure.Services;

public class PostService(
      IUnitOfWork unitOfWork,
    IFileService fileService,
    AppDbContext context
    ) : IPostService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IFileService _fileService = fileService;
    private readonly AppDbContext _context = context;

    public async Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId, CancellationToken cancellationToken)
    {
        var userFavourites = await _context.Favourites
                .AsNoTracking()
                .Where(x => x.UserId == userId && !x.Post.IsDeleted && x.Post.NrOfReports < 5)
                .Include(x => x.Post)
                .ThenInclude(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new PostFavouriteCreationVM { Post = x.Post, FavouriteTime = x.CreatedDate })
                .ToListAsync(cancellationToken) ?? [];

        return userFavourites;
    }

    public async Task<Post> GetPostDetailsAsync(int postId)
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
            return new Post();

        post.Comments = post.Comments?
                        .OrderByDescending(c => c.CreatedDate)
                        .ToList();

        return post;
    }

    public async Task<SendNotificationDto> CreatePostAsync(PostDto postDto, ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var sendNotificationDto = new SendNotificationDto();

        var post = new Post
        {
            Content = postDto.Content,
            UserId = user.Id,
        };

        // Image
        if (postDto.Image != null && postDto.Image.Length > 0 &&
            postDto.Image.ContentType.Contains("image"))
        {
            post.ImgName = await _fileService.UploadImageAsync(postDto.Image, "Posts", cancellationToken: cancellationToken);
        }

        // Hashtags
        if (!string.IsNullOrEmpty(post.Content))
        {
            var postHashtags = post.Content.GetHashtags();

            var existingHashtags = await _unitOfWork.Hashtag
                .GetAllAsync(x => postHashtags.Contains(x.Title), cancellationToken: cancellationToken);

            var existingHashtagsDict = existingHashtags.ToDictionary(x => x.Title);

            foreach (var hashtag in postHashtags)
            {
                if (!existingHashtagsDict.TryGetValue(hashtag, out var hashtagDB))
                {
                    hashtagDB = new Hashtag
                    {
                        Title = hashtag,
                        Count = 1
                    };

                    await _unitOfWork.Hashtag.SaveAsync(hashtagDB, user.FullName, cancellationToken);
                    existingHashtagsDict[hashtag] = hashtagDB;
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

        sendNotificationDto.SendNotification = true;
        sendNotificationDto.Data = post.Id;
        return sendNotificationDto;
    }


    public async Task<SharedData.enPostActions> RemoveHidePostAsync(int id, ApplicationUser user, CancellationToken cancellationToken = default) // id not post id because of the deleteItem js ajax call
    {
        // if the post owner remove 
        // else only hide

        var post = await _unitOfWork.Post.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

        if (post == null)
            return SharedData.enPostActions.None;

        if (post.UserId == user.Id) // owner : remove
        {
            post.IsDeleted = true;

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
                            await _unitOfWork.PostHashtag.Remove(post.Id, hashtagDB.Id, cancellationToken);
                            _unitOfWork.Hashtag.Remove(hashtagDB);
                        }
                        else
                        {
                            hashtagDB.Count--;
                            await _unitOfWork.Hashtag.SaveAsync(hashtagDB, user.FullName, cancellationToken);
                        } // todo: we need to handle the post counter with this ajax call
                    }
                }
            }

            await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return SharedData.enPostActions.Delete;

        }
        else // non-owner : hide 
        {
            var exists = await _unitOfWork.HiddenPost.GetAsync(x => x.UserId == user.Id && x.PostId == id, cancellationToken: cancellationToken);

            if (exists == null)
            {
                exists = new HiddenPost
                {
                    PostId = id,
                    UserId = user.Id,
                };

                await _unitOfWork.HiddenPost.SaveAsync(exists, user.FullName, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return SharedData.enPostActions.Hide;

        }
    }



    public async Task<SendNotificationDto> TogglePostLikeAsync(PostLikeDto postlikeDto, UserCardDto userDto, CancellationToken cancellationToken = default)
    {
        var sendNotificationDto = new SendNotificationDto { SendNotification = false };

        var like = await _unitOfWork.Like.GetAsync(l => l.UserId == userDto.UserId && l.PostId == postlikeDto.PostId, cancellationToken: cancellationToken);

        if (like is not null)
        {
            _unitOfWork.Like.Remove(like);
        }
        else
        {

            like = new Like
            {
                PostId = postlikeDto.PostId,
                UserId = userDto.UserId,
                CreatedBy = userDto.FullName,
                CreatedDate = DateTime.UtcNow,

            };

            await _unitOfWork.Like.SaveAsync(like, userDto.FullName, cancellationToken);
  
            if(postlikeDto.PostUserId != userDto.UserId) // i don't need to send notification for myself
            sendNotificationDto.SendNotification = true;
        }

        await _unitOfWork.CompleteAsync(cancellationToken);

        return sendNotificationDto;
    }



    public async Task<bool> TogglePostFavouriteAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var isFavourite = false;
        var favouriteRecord = await _unitOfWork.Favourite.GetAsync(
            x => x.UserId == user.Id && x.PostId == postId, cancellationToken: cancellationToken);

        if (favouriteRecord is not null)
        {
            _unitOfWork.Favourite.Remove(favouriteRecord);
            isFavourite = false;
        }
        else
        {

            favouriteRecord = new Favourite
            {
                UserId = user.Id,
                PostId = postId
            };

            await _unitOfWork.Favourite.SaveAsync(favouriteRecord, user.FullName, cancellationToken);
            isFavourite = true;
        }
        await _unitOfWork.CompleteAsync(cancellationToken);

        return isFavourite;
    }


    public async Task<SharedData.enPostActions> TogglePostVisabilityAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Post.GetAsync(
            x => x.Id == postId, cancellationToken: cancellationToken);

        if (post is null)
            return SharedData.enPostActions.None;

        post.IsPrivate = !post.IsPrivate;

        await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken: cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return post.IsPrivate ? SharedData.enPostActions.Private : SharedData.enPostActions.Public;
    }


}
