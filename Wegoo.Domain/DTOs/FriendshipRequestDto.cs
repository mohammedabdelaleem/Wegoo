using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

    public class FriendshipRequestDto
{
    public int Id { get; set; }
    public string SenderId { get; set; }
    public string ReciverId { get; set; }
    public string Status { get; set; }

}
