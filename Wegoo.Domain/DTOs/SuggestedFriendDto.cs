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
        public int FriendsCount { get; set; }
    //public string FriendsCountDisplay => FriendsCount == 0 ? "0 Friends" : FriendsCount == 1 ? "1 Friend" : $"{FriendsCount} Friends";
    public bool IsPending { get; set; }

}
