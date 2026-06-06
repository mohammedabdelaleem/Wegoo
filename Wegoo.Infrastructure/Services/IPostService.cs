using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;

namespace Wegoo.Infrastructure.Services;

public interface IPostService
{

    Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId, CancellationToken cancellationToken);

    Task<Post> GetPostDetailsAsync(int postId);
    Task CreatePostAsync(PostDto postDto, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<SharedData.enPostActions> RemoveHidePostAsync(int id, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<SendNotificationDto> TogglePostLikeAsync(PostLikeDto postlikeDto, ApplicationUser user, CancellationToken cancellationToken = default);


    Task<bool> TogglePostFavouriteAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<SharedData.enPostActions> TogglePostVisabilityAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);

}
