using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wegoo.Domain.DTOs;

namespace Wegoo.Infrastructure.Services;

public class AdminDashboardService(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager)
    : IAdminDashboardService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<HomeAdminDto> GetDashboardAsync(
       CancellationToken cancellationToken = default)
    {
        return new HomeAdminDto
        {
            Statistics = await GetSystemStatisticsAsync(cancellationToken),

            RecentReports = await GetRecentReportsAsync(
                5,
                cancellationToken),

            RecentUsers = await GetRecentUsersAsync(
                5,
                cancellationToken),

            TopHashtags = await GetTopHashtagsAsync(
                10,
                cancellationToken)
        };
    }

    public async Task<DashboardStatisticsDto> GetSystemStatisticsAsync(
    CancellationToken cancellationToken = default)
    {
        return new DashboardStatisticsDto
        {
            UsersCount = await _userManager.Users
                .CountAsync(cancellationToken),

            PostsCount = await _unitOfWork.Post
                .CountAsync(
                    x => !x.IsDeleted,
                    cancellationToken: cancellationToken),

            ReportedPostsCount = await _unitOfWork.Post
                .CountAsync(
                    x => !x.IsDeleted && x.NrOfReports > 0,
                    cancellationToken: cancellationToken),

            TotalReportsCount = await _unitOfWork.Report
                .CountAsync(
                    x => !x.IsDeleted,
                    cancellationToken: cancellationToken)
        };
    }


    public async Task<List<ReportedPostDto>> GetRecentReportsAsync(
    int take = 5,
    CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Report
            .GetQueryable(x => !x.IsDeleted)
            .GroupBy(x => new
            {
                x.PostId,
                x.Post.Content,
                x.Post.ImgName,
                PostOwnerName = x.Post.User.FullName
            })
            .Select(g => new ReportedPostDto
            {
                PostId = g.Key.PostId,
                Content = g.Key.Content,
                ImgName = g.Key.ImgName,
                PostOwnerName = g.Key.PostOwnerName,
                ReportsCount = g.Count(),
                LastReportedAt = g.Max(x => x.CreatedDate)
            })
            .OrderByDescending(x => x.ReportsCount)
            .Take(take)
            .ToListAsync(cancellationToken);
    }


    public async Task<List<UserSummaryDto>> GetRecentUsersAsync(
    int take = 5,
    CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .Select(x => new UserSummaryDto
            {
                Id = x.Id,
                FullName = x.FullName,
                ImageName = x.ImageName,
                CreatedDate = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }


    public async Task<List<TopHashtagDto>> GetTopHashtagsAsync(
    int take = 10,
    CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Hashtag
            .GetQueryable()
            .OrderByDescending(x => x.Count)
            .Take(take)
            .Select(x => new TopHashtagDto
            {
                Title = x.Title,
                Count = x.Count
            })
            .ToListAsync(cancellationToken);
    }
}
