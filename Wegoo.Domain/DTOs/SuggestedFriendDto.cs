using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Domain.DTOs;

    public class SuggestedFriendDto
    {
        public string UserId { get; set; }
        public string ImageName { get; set; }
        public string FullName { get; set; }

    // working on matual friends like facebook i prefer this 
    public int MutualFriendsCount { get; set; }
  
      public bool IsPending { get; set; }

}
