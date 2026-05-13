using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.Services;

namespace Wegoo.Web.Controllers;

[Authorize]
public class FriendsController(
    UserManager<ApplicationUser> userManager,
    IFriendshipService friendshipService) : BaseController(userManager)
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IFriendshipService _friendshipService = friendshipService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
    {
        var userId = User.GetUserId();

        var vm = new FriendsPageVm
        {
            AllFriends = await _friendshipService
               .GetAllFriendsAsync(userId, cancellationToken),

            SuggestedFriends = await _friendshipService.GetSuggestedFriendsAsync(userId,cancellationToken),

            FriendRequests = await _friendshipService
               .GetFriendRequestsAsync(userId, cancellationToken)
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendFriendRequest(string reciverId, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();

        var isSucceed = await _friendshipService.SendFriendRequestAsync(userId, reciverId, cancellationToken);

        return isSucceed ? Ok(new 
        {
            success = true,
            message = "Friend request Added Successfully"
        })
            : 
            
            BadRequest(new
        {
            success = false,
            message = "Friend request already exists"
        }); 
        
    }



}
