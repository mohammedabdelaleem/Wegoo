using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class UserSummaryDto
{
    public string Id { get; set; }

    public string FullName { get; set; }

    public string? ImageName { get; set; }

    public DateTime CreatedDate { get; set; }
}