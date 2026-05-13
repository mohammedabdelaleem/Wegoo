using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Wegoo.Domain.DTOs;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.Services;

namespace Wegoo.Web.ViewComponents;

public class SuggestedFriendsViewComponent(IFriendshipService frindshipService) : ViewComponent
{
    private readonly IFriendshipService _frindshipService = frindshipService;

    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken=default)
    {

        // Dto vs VM
        var userId = ((ClaimsPrincipal)User).GetUserId();
        var suggestedFriendsForTheCurrentUserDto = await _frindshipService.GetSuggestedFriendsAsync(userId, cancellationToken);


        var suggestedFriendsForTheCurrentUserVm = suggestedFriendsForTheCurrentUserDto
            .Select(u => new SuggestedFriendVm
            {
                UserId = u.UserId,
                FullName = u.FullName,
                ImageName = u.ImageName,
                //FriendsCount = u.FriendsCount,
                IsPending = u.IsPending
            }).ToList();

        return View(suggestedFriendsForTheCurrentUserVm);
    }
}
