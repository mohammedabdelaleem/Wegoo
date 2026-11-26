using Wegoo.Domain.DTOs.Admin;
using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.AnnouncementsSend)]
public class AnnouncementsController(
    IAnnouncementService announcementService,
    IAuditService auditService,
    RoleManager<ApplicationRole> roleManager) : AdminControllerBase
{
    private readonly IAnnouncementService _announcementService = announcementService;
    private readonly IAuditService _auditService = auditService;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        return View(new AnnouncementsVm
        {
            Roles = await _roleManager.Roles
                .Where(r => !r.IsDeleted)
                .OrderBy(r => r.Name)
                .Select(r => r.Name!)
                .ToListAsync(cancellationToken),
            History = await _auditService.GetPagedAsync(
                new AuditFilter { Module = "Announcements" }, page, 10, cancellationToken)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Send(string message, string? role, CancellationToken cancellationToken)
    {
        Notify(await _announcementService.BroadcastAsync(User, message, role, cancellationToken));
        return RedirectToAction(nameof(Index));
    }
}
