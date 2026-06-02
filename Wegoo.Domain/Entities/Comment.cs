using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public string Content { get; set; }

        [MaxLength(255)]
        public string UserId { get; set; }
        public int PostId { get; set; }

        public ApplicationUser User { get; set; }
        public Post Post { get; set; }
    }
}
