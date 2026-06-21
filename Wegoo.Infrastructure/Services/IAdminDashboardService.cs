using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wegoo.Domain.DTOs;

namespace Wegoo.Infrastructure.Services;

public interface IAdminDashboardService
{

    Task<HomeAdminDto> GetDashboardAsync(
        CancellationToken cancellationToken = default);

    Task<List<ReportedPostDto>> GetRecentReportsAsync(
     int take = 5,
     CancellationToken cancellationToken = default);

    Task<List<UserSummaryDto>> GetRecentUsersAsync(
        int take = 5,
        CancellationToken cancellationToken = default);

    Task<List<TopHashtagDto>> GetTopHashtagsAsync(
        int take = 10,
        CancellationToken cancellationToken = default);

    Task<DashboardStatisticsDto> GetSystemStatisticsAsync(
        CancellationToken cancellationToken = default);
}
