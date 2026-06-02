using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.Entities;

public class Follow : BaseEntity
{
    // followers are the people who have subscribed to see your content.
    // Following on the other hand, refers to the list of accounts that you have subscribed to see

    public ApplicationUser Follower { get; set; }

    [MaxLength(255)]
    public string FollowerId { get; set; }

    public ApplicationUser Following { get; set; }

    [MaxLength(255)]
    public string FollowingId { get; set; }
}
