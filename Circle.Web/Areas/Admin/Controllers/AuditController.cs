using Wegoo.Domain.DTOs.Admin;
using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.AuditView)]
public class AuditController(IAuditService auditService) : AdminControllerBase
{
    private readonly IAuditService _auditService = auditService;

    public async Task<IActionResult> Index(
        [FromQuery] AuditFilter filter, int page = 1, CancellationToken cancellationToken = default)
    {
        return View(new AuditIndexVm
        {
            Filter = filter,
            Result = await _auditService.GetPagedAsync(filter, page, await GetPageSizeAsync(cancellationToken), cancellationToken),
            Modules = await _auditService.GetModulesAsync(cancellationToken)
        });
    }
}
