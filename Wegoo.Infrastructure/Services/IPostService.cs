using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;


namespace Wegoo.Infrastructure.Services;

public interface IPostService
{

    Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId, CancellationToken cancellationToken);

    Task<Post> GetPostDetailsAsync(int postId);
    Task<SendNotificationDto> CreatePostAsync(PostDto postDto, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<enPostActions> RemoveHidePostAsync(int id, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<SendNotificationDto> TogglePostLikeAsync(PostLikeDto postlikeDto, UserCardDto userDto, CancellationToken cancellationToken = default);


    Task<bool> TogglePostFavouriteAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);

    Task<enPostActions> TogglePostVisabilityAsync(int postId, ApplicationUser user, CancellationToken cancellationToken = default);

   
    Task<EditPostResultDto> EditPostAsync(
    EditPostDto dto,
    ApplicationUser user,
    CancellationToken cancellationToken = default);
}
