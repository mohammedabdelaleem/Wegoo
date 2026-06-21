using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class DashboardStatisticsDto
{
    public int UsersCount { get; set; }

    public int PostsCount { get; set; }

    public int ReportedPostsCount { get; set; }

    public int TotalReportsCount { get; set; }
}