using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Utilities.Extensions;
using Wegoo.Infrastructure.Services;
using Wegoo.Domain.DTOs;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Web.Controllers;

[Authorize]
public class FriendsController(
    UserManager<ApplicationUser> userManager,
    IFriendshipService friendshipService,
    INotificationService notificationService) : BaseController(userManager)
{

    private readonly IFriendshipService _friendshipService = friendshipService;
    private readonly INotificationService _notificationService = notificationService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
    {

        var userId = User.GetUserId();
        var allFriends = await _friendshipService.GetAllFriendshipsAsync(cancellationToken);


        var vm = new FriendsPageVm
        {
            AllFriends = await _friendshipService
               .GetAllFriendsForUserAsync(userId, allFriends,cancellationToken),

            SuggestedFriends = await _friendshipService.GetSuggestedFriendsAsync(userId,30, allFriends, cancellationToken),

            RecivedFriendRequests = await _friendshipService
               .GetRecivedFriendRequestsAsync(userId, allFriends, cancellationToken),

            SentFriendRequests = await _friendshipService
               .GetSentFriendRequestsAsync(userId, allFriends, cancellationToken)
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> SendFriendRequest(string reciverId, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var fullname = User.GetUserFullname()!;
        var imageName = User.GetUserImageName()!;

        var isSucceed = await _friendshipService.SendFriendRequestAsync(userId, reciverId, cancellationToken);


        if (isSucceed)
        {
            var notificationDto = new NotificationDto
            {
                Message = _notificationService.GenerateMessage(NotificationTypes.FriendRequest),
                CreateAt = DateTime.UtcNow,
                Type = NotificationTypes.FriendRequest,
                RecieverId = reciverId,
                SenderId=userId,
                SenderFullName = fullname,
                SenderImageName = imageName,
            };

            await _notificationService.SendNotificationAsync(notificationDto, cancellationToken);
        }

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

    [HttpPost]
    public async Task<IActionResult> ManageFriendshipRequest(
    int requestId,
    string newStatus,
    CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId()!;
        var fullname = User.GetUserFullname()!;
        var imageName = User.GetUserImageName()!;

        var request = await _friendshipService.ManageFriendshipRequstAsync(
            requestId,
            newStatus,
            cancellationToken);

        if(request.Id > 0 && newStatus == FriendshipRequestStatus.Accepted)
        {
            var notificationDto = new NotificationDto
            {
                Message = _notificationService.GenerateMessage(NotificationTypes.FriendShipApproved),
                CreateAt = DateTime.UtcNow,
                Type = NotificationTypes.FriendRequest,
                SenderId = userId,
                RecieverId = request.SenderId,
                SenderFullName = fullname,
                SenderImageName = imageName,
            };

            await _notificationService.SendNotificationAsync(notificationDto, cancellationToken);
        }

        return Ok(new
        {
            success = true,
            status = newStatus
        });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFriend(
    string friendId,
    CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        await _friendshipService.RemoveFriendshipAsync(
            currentUserId,
            friendId,
            cancellationToken);

        return Ok(new
        {
            success = true
        });
    }


}
