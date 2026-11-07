using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class SendNotificationDto
{
    public bool SendNotification { get; set; }
    public object? Data { get; set; }

    public string? ImgName { get; set; }
}
