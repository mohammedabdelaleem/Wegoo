using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.Entities.NessessaryVM;

public class PostFavouriteCreationVM
{
    public Post Post { get; set; }
    public DateTime FavouriteTime { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
}
