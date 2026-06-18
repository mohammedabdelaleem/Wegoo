using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.Entities;

public class Notification : BaseEntity
{

    [MaxLength(100)]
    public string Type { get; set; }

    public string Message { get; set; }

    [MaxLength(255)]
    public string RecieverId { get; set; }

    [MaxLength(255)]
    public string SenderId { get; set; }

    [MaxLength(255)]
    public string SenderFullName { get; set; }
    public string? SenderImageName { get; set; }

    public bool IsRead { get; set; }

    public int? PostId { get; set; }
    public int? StoryId { get; set; }

    //todo: i need to distinct using {post id, user id, notification type}
}
