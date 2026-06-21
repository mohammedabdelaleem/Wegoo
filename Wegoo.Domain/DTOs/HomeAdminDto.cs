using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class HomeAdminDto
{
    public DashboardStatisticsDto Statistics { get; set; } = new();

    public List<ReportedPostDto> RecentReports { get; set; } = [];

    public List<UserSummaryDto> RecentUsers { get; set; } = [];

    public List<TopHashtagDto> TopHashtags { get; set; } = [];
}
