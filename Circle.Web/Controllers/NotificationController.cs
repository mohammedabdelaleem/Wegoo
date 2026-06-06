using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Utilities.Extensions;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Controllers;

[Authorize]
public class NotificationController(
    UserManager<ApplicationUser> userManager,
    INotificationService notificationService) : BaseController(userManager)
{
    private readonly INotificationService _notificationService = notificationService;

    [HttpGet]
    public async Task<IActionResult> GetUnReadNotifications(CancellationToken cancellationToken=default)
    {
        string userId = User.GetUserId()!;
        var count = await _notificationService.GetUnReadNotificationCountAsync(userId,cancellationToken);
        return Json(count); // MVC Style
        //return Ok(count); // Api Style

    }
}
