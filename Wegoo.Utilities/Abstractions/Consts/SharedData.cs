using Wegoo.Domain.Entities;

namespace Wegoo.Utilities.Abstractions.Consts;

public static class SharedData
{
    public enum SettingsPhotoes
    {
        Logo = 1,
        MiddleBanner = 2,
        LastBanner = 3
    }

    public const string StateManagementKey = "Cart";
    public const string MainTitle = "Dashboard_X";

    public const int MaxNumberOfReports = 5;

    public const string DefaultImageName = "x.png";
    public const string ProfileImageName = "profile.jpg";

    public enum OrderBy
    {
        Ascending,
        Descending
    }

    public class FriendshipRequestStatus
    {
        public const string Pending = "Pending";
        public const string Accepted = "Accepted";
        public const string Rejected = "Rejected";
        public const string Cancelled = "Cancelled";
    }
    public enum SidebarOptions
    {
        Feed,
        Favourites,
        Friends,
        Settings
    }

    public enum enPostActions
    {
        Public,
        Private,
        Hide,
        Delete,
        None,
    }

    public static class CustomeClaims
    {
        public static string FullName = "FullName";
        public static string ImageName = "ImageName";
    }


    public static class NotificationTypes
    {
        public const string NewPost = "NewPost"; // ok
        public const string Like = "Like"; // ok
        public const string Favourite = "Favourite"; // ok
        public const string Story = "Story"; // ok
        public const string AddComment = "AddComment"; // ok
        //public const string RemoveComment = "RemoveComment"; 
        //public const string UpdateComment = "UpdateComment";
        //public const string LikeComment = "LikeComment"; 
        public const string FriendRequest = "FriendRequest"; 
        public const string FriendShipRejection = "FriendShipRejection"; 
        public const string FriendShipApproved = "FriendShipApproved"; 
    }


}
