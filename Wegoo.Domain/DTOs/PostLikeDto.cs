using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class PostLikeDto
{
    public int PostId { get; set; }
    public string PostUserId { get; set; }
}
