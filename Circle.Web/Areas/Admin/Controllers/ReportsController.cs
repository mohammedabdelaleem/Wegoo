using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.ViewModels.Admin;

namespace Wegoo.Web.Areas.Admin.Controllers;

[Area(nameof(DefaultRoles.Admin))]
[Authorize(Roles = nameof(DefaultRoles.Admin))]
public class ReportsController(IUnitOfWork unitOfWork) : Controller
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
    {
        var reports = await _unitOfWork.Report
            .GetQueryable(predicate: r => !r.IsDeleted)
            .GroupBy(r => new
            {
                r.PostId,
                r.Post.Content,
                r.Post.ImgName,
                PostOwnerName = r.Post.User.FullName
            })
            .Select(g => new ReportedPostVM
            {
                PostId = g.Key.PostId,
                Content = g.Key.Content,
                ImgName = g.Key.ImgName,
                PostOwnerName = g.Key.PostOwnerName,
                ReportsCount = g.Count(),
                LastReportedAt = g.Max(x => x.CreatedDate)
            })
            .OrderByDescending(x => x.ReportsCount)
            .ToListAsync(cancellationToken);

        var vm = new ReportsDashboardVM
        {
            ReportedPosts = reports,

            ReportedPostsCount = reports.Count,

            TotalReportsCount = reports.Sum(x => x.ReportsCount),

            HighestReportsCount = reports.Any()
                ? reports.Max(x => x.ReportsCount)
                : 0
        };

        return View(vm);
    }


    public async Task<IActionResult> Review(int postId)
    {
        var reports = await _unitOfWork.Report
            .GetQueryable(
            predicate: (r) => !r.IsDeleted,
            include: q => q
                .Include(x => x.User)
                .Include(x => x.Post).ThenInclude(p => p.User))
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
            }).ToList(),
            ReasonsSummary = reports
                .GroupBy(x => x.Reason.Trim())
                .Select(g => new ReasonSummaryVM
                {
                    Reason = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList()
        };

        return View(vm);
    }


    [HttpPost]
    public async Task<IActionResult> DeletePost(int postId, CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Post.GetAsync(x => x.Id == postId, cancellationToken: cancellationToken);

        if (post is null)
            return NotFound();

        post.IsDeleted = true;

        //delete all post reports : later we can save it for auditing
        await _unitOfWork.Report
             .GetQueryable(r => r.PostId == postId)
             .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.IsDeleted, true), cancellationToken);

        await _unitOfWork.Post.SaveAsync(
        post,
        User.GetUserFullname()!,
        cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Dismiss(int postId,CancellationToken cancellationToke=default)
    {
        await _unitOfWork.Report
            .GetQueryable(r => r.PostId == postId)
            .ExecuteUpdateAsync(
                x => x.SetProperty(r => r.IsDeleted, true),cancellationToke);

        return RedirectToAction(nameof(Index));
    }
}
