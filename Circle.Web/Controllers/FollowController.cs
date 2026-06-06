using Microsoft.AspNetCore.Mvc;
using Wegoo.Utilities.Extensions;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Controllers;

public class FollowController(
    UserManager<ApplicationUser> userManager,
    IFriendshipService friendshipService,
    IFollowService followService) : BaseController(userManager)
{
    private readonly IFriendshipService _friendshipService = friendshipService;
    private readonly IFollowService _followService = followService;

    [HttpPost]
    public async Task<IActionResult> ToggleFollow(
     string followingId,
     CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        var isFollowing = await _followService
            .ToggleFollowAsync(
                currentUserId,
                followingId,
                cancellationToken);

        return Ok(new
        {
            success = true,
            isFollowing
        });
    }
}

