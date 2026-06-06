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
        public readonly static string NewPost = "NewPost";
        public readonly static string Like = "Like"; 
        public readonly static string Favourite = "Favourite"; 
        public readonly static string AddComment = "AddComment"; 
        public readonly static string RemoveComment = "RemoveComment"; 
        public readonly static string UpdateComment = "UpdateComment"; 
        public readonly static string LikeComment = "LikeComment"; 
    }


}
