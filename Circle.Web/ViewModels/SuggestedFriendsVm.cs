using System.ComponentModel.DataAnnotations;

namespace Wegoo.Web.ViewModels
{
  public class SuggestedFriendsVm
    {
        public string UserId { get; set; }
        public string ImageName { get; set; }
        public string FullName { get; set; }
        public int FriendsCount { get; set; }
        public string FriendsCountDisplay => FriendsCount==0 ? "0 Friends" : FriendsCount == 1?"1 Friend" : $"{FriendsCount} Friends";
    }
}