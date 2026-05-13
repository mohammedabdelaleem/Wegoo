
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class FriendCardDto
{
    public string UserId { get; set; } = default!;

    public string FullName { get; set; } = default!;

    public string? ImageName { get; set; }

    public int MutualFriendsCount { get; set; }

    public bool IsFriend { get; set; }

    public bool IsPending { get; set; }

    public bool IsRequestReceived { get; set; }
}