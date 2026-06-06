using Microsoft.AspNetCore.Mvc;
using Stripe;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;
using Wegoo.Infrastructure.Services;
using Wegoo.Utilities.Extensions;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Infrastructure.Repository;

public class PostRepository(
    AppDbContext context,
    IHashtagRepository hashtagRepository,
    IFileService fileService
    //INotificationService notificationService
    )
    : GenericRepository<Post>(context), IPostRepository
{
    private readonly AppDbContext _context = context;
    private readonly IHashtagRepository _hashtagRepository = hashtagRepository;
    private readonly IFileService _fileService = fileService;
    //private readonly INotificationService _notificationService = notificationService;

    public async Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId, CancellationToken cancellationToken)
    {
        var userFavourites = await _context.Favourites
			    .AsNoTracking()
                .Where(x=>x.UserId == userId && !x.Post.IsDeleted && x.Post.NrOfReports<5)
                .Include(x => x.Post)
                .ThenInclude(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x=>new PostFavouriteCreationVM {Post= x.Post,FavouriteTime= x.CreatedDate })
				.ToListAsync(cancellationToken) ?? [];




		return userFavourites;
    }

    // custome for this service 

    public async Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken)
	{
		var item = await GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

		return (item != null && !string.IsNullOrEmpty(item.ImgName)) ?
					 item.ImgName : "x.png";

	}

   
	public async Task<Post> GetPostDetailsAsync(int postId)
	{
        var post = await GetAsync(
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

    public async Task CreatePostAsync(PostDto postDto,ApplicationUser user, CancellationToken cancellationToken = default)
    {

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

            var existingTags = await _context.Hashtags
                .Where(x => postHashtags.Contains(x.Title))
                .ToListAsync(cancellationToken);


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

                    await _hashtagRepository.SaveAsync(hashtagDB, user.FullName, cancellationToken);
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
        await SaveAsync(post, user.FullName, cancellationToken);

    }

    public async Task<SharedData.enPostActions> RemoveHidePostAsync(int id, ApplicationUser user, CancellationToken cancellationToken = default) // id not post id because of the deleteItem js ajax call
    {
        // if the post owner remove 
        // else only hide

        var post = await GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

        if (post == null)
            return SharedData.enPostActions.None;

        if (post.UserId == user.Id) // owner : remove
        {
            post.IsDeleted = true;
            await SaveAsync(post, user.FullName, cancellationToken);

            // decrease post hashtags
            if (!string.IsNullOrEmpty(post.Content))
            {
                var postHashtags = post.Content.GetHashtags();

                foreach (var hashtag in postHashtags)
                {
                    var hashtagDB = await _context.Hashtags.Where(x => x.Title == hashtag).FirstOrDefaultAsync(cancellationToken);
                   
                    if (hashtagDB is not null)
                    {
                        if (hashtagDB.Count == 1)
                        {
                            _context.Hashtags.Remove(hashtagDB);
                        }
                        else
                        {
                            hashtagDB.Count--;

                            hashtagDB.UpdatedBy = user.FullName;
                            hashtagDB.UpdatedDate = DateTime.UtcNow;

                        } // todo: we need to handle the post counter with this ajax call
                    }
                }


            }

            await _context.SaveChangesAsync(cancellationToken);
            return SharedData.enPostActions.Delete;

        }
        else // non-owner : hide 
        {
            var exists = await _context.HiddenPosts.Where(x => x.UserId == user.Id && x.PostId == id).FirstOrDefaultAsync(cancellationToken);
           
            if (exists == null)
            {
                exists = new HiddenPost
                {
                    PostId = id,
                    UserId = user.Id,
                    CreatedBy = user.FullName,
                    CreatedDate = DateTime.UtcNow,
                };

                await _context.HiddenPosts.AddAsync(exists, cancellationToken);
               

            }


            await _context.SaveChangesAsync(cancellationToken);
            return SharedData.enPostActions.Hide;

        }
    }



    public async Task<SendNotificationDto> TogglePostLikeAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var sendNotificationDto = new SendNotificationDto { SendNotification = false };

        var like = await _context.Likes.Where(l => l.UserId == user.Id && l.PostId == postId).FirstOrDefaultAsync( cancellationToken);

        if (like is not null)
        {
            _context.Likes.Remove(like);
        }
        else
        {

            var newLike = new Like
            {
                PostId = postId,
                UserId = user.Id,
                CreatedBy= user.FullName,
                CreatedDate= DateTime.UtcNow,

            };

            await _context.Likes.AddAsync(newLike,  cancellationToken);
            sendNotificationDto.SendNotification= true;  
        }

        await _context.SaveChangesAsync(cancellationToken);
        return sendNotificationDto;
    }



    public async Task<bool> TogglePostFavouriteAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default)
    {


        var favouriteRecord = await _context.Favourites.Where(
            x => x.UserId == user.Id && x.PostId == postId).FirstOrDefaultAsync(cancellationToken);

        if (favouriteRecord is not null)
        {
            _context.Favourites.Remove(favouriteRecord);
        }
        else
        {

            var newFavouriteRecord = new Favourite
            {
                UserId = user.Id,
                PostId = postId,
                CreatedBy = user.FullName,
                CreatedDate = DateTime.UtcNow,
            };

            await _context.Favourites.AddAsync(newFavouriteRecord, cancellationToken: cancellationToken);
        }
        await _context.SaveChangesAsync(cancellationToken);

        return  favouriteRecord == null ;
    }


    public async Task<SharedData.enPostActions> TogglePostVisabilityAsync(int postId,ApplicationUser user, CancellationToken cancellationToken = default)
    {
        

        var post = await GetAsync(
            x => x.Id == postId, cancellationToken: cancellationToken);

        if (post is null)
           return SharedData.enPostActions.None;

        post.IsPrivate = !post.IsPrivate;

        await SaveAsync(post, user.FullName, cancellationToken: cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return post.IsPrivate ? SharedData.enPostActions.Private : SharedData.enPostActions.Public;
        
    }

}
