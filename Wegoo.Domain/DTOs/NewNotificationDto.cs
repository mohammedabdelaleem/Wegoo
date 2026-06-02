using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class NewNotificationDto
{
    public string Message { get; set; }
    public string Type { get; set; }
    public string RecieverId { get; set; }
}
