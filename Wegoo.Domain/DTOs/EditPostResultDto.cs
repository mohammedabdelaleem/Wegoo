using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class EditPostResultDto
{
    public bool Success { get; set; }

    public int PostId { get; set; }

    public string? Content { get; set; }

    public string? ImgName { get; set; }
    public DateTime UpdatedAt { get; set; }

}