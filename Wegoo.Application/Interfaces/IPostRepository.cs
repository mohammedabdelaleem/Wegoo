
using System.Linq.Expressions;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;
using Wegoo.Utilities.Abstractions.Consts;

namespace Wegoo.Application.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{

	Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);


	Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId,  CancellationToken cancellationToken);

	Task<Post> GetPostDetailsAsync(int postId);
	Task CreatePostAsync(PostDto postDto, ApplicationUser user, CancellationToken cancellationToken = default);

	Task<SharedData.enPostActions> RemoveHidePostAsync(int id, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<SendNotificationDto> TogglePostLikeAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);


	Task<bool> TogglePostFavouriteAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);

	Task<SharedData.enPostActions> TogglePostVisabilityAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);
    }
