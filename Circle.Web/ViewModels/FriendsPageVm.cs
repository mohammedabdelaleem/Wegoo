using Wegoo.Domain.DTOs;

namespace Wegoo.Web.ViewModels;

public class FriendsPageVm
{
    public IEnumerable<FriendCardDto> AllFriends { get; set; }
        = [];

    public IEnumerable<SuggestedFriendDto> SuggestedFriends { get; set; }
        = [];

    public IEnumerable<FriendRequestDto> RecivedFriendRequests { get; set; }
        = [];

    public IEnumerable<FriendRequestDto> SentFriendRequests { get; set; }
        = [];
}