using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Wegoo.Domain.DTOs;

// (online status) (img) [Mohammed Abdelaleem] Likes Your Post 🖤  ==> just now
// (online status) (img) [Said Ali] Added New Post 📤              ==> 32 mins ago

public class NotificationDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string Message { get; set; }

    public string RecieverId {get;set;}

    public string SenderId { get; set; }
    public string SenderFullName { get; set; }
    public string? SenderImageName { get; set; }

    public int UnReadNotificationCount { get; set; }
    public DateTime CreateAt { get; set; }
    public int? PostId { get; set; }
    public int? StoryId { get; set; }

    public bool IsRead { get; set; }
}