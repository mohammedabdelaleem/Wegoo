using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Application.Interfaces;
using Wegoo.Web.ViewModels.Admin;

namespace Wegoo.Web.Areas.Admin.Controllers;

[Area(nameof(DefaultRoles.Admin))]
[Authorize(Roles = nameof(DefaultRoles.Admin))]
public class ReportsController(IUnitOfWork unitOfWork) : Controller
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<IActionResult> Index()
    {
        var reports = await _unitOfWork.Report.GetQueryable()
            .GroupBy(r => new
            {
                r.PostId,
                r.Post.Content,
                r.Post.ImgName,
                OwnerName = r.Post.User.FullName
            })
            .Select(g => new ReportedPostVM
            {
                PostId = g.Key.PostId,
                Content = g.Key.Content,
                ImgName = g.Key.ImgName,
                PostOwnerName = g.Key.OwnerName,
                ReportsCount = g.Count(),
                LastReportedAt = g.Max(x => x.CreatedDate)
            })
            .OrderByDescending(x => x.ReportsCount)
            .ToListAsync();

        return View(reports ?? []);
    }


    public async Task<IActionResult> Review(int postId)
    {
        var reports = await _unitOfWork.Report
            .GetQueryable(include: q=>q
                .Include(x=>x.User)
                .Include(x=>x.Post).ThenInclude(p=>p.User))
            .Where(x => x.PostId == postId)
            .ToListAsync();

        if (!reports.Any())
            return NotFound();

        var vm = new ReportReviewVM
        {
            PostId = postId,
            Content = reports.First().Post.Content,
            ImgName = reports.First().Post.ImgName,
            PostOwnerName = reports.First().Post.User.FullName,
            ReportsCount = reports.Count,

            Reports = reports.Select(x => new ReportItemVM
            {
                ReporterName = x.User.FullName,
                Reason = x.Reason,
                ReportedAt = x.CreatedDate
            }).ToList()
        };

        return View(vm);
    }
}
