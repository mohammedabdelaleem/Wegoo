using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class FollowUserDto
{

    public string UserId { get; set; } = default!;

    public string FullName { get; set; } = default!;

    public string? ImageName { get; set; }

    public int MutualFriendsCount { get; set; }


}