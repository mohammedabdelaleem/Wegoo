using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Wegoo.Domain.DTOs;
using Wegoo.Utilities.Extensions;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.ViewComponents;

public class SuggestedFriendsViewComponent(IFriendshipService frindshipService) : ViewComponent
{
    private readonly IFriendshipService _frindshipService = frindshipService;

    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken=default)
    {
        var allFriends = await _frindshipService.GetAllFriendshipsAsync(cancellationToken);
        // Dto vs VM
        var userId = ((ClaimsPrincipal)User).GetUserId();
        var suggestedFriendsForTheCurrentUserDto = await _frindshipService.GetSuggestedFriendsAsync(userId, size:6, allFriends, cancellationToken);


        var suggestedFriendsForTheCurrentUserVm = suggestedFriendsForTheCurrentUserDto
            .Select(x => new SuggestedFriendVm
            {
                UserId = x.UserId,
                FullName = x.FullName,
                ImageName = x.ImageName,
                IsPending = x.IsPending,
                MutualFriendsCount = x.MutualFriendsCount
            }).ToList();

        return View(suggestedFriendsForTheCurrentUserVm);
    }
}
