using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

public class EditPostDto : PostDto
{
    public int PostId { get; set; }


    public bool RemoveImage { get; set; }
}