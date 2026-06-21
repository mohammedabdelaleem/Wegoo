using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class ReportedPostDto
{
    public int PostId { get; set; }

    public string PostOwnerName { get; set; }

    public string? Content { get; set; }
    public string? ImgName { get; set; }

    public int ReportsCount { get; set; }

    public DateTime LastReportedAt { get; set; }
}
