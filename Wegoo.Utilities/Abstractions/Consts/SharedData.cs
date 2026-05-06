using Wegoo.Domain.Entities;

namespace Wegoo.Utilities.Abstractions.Consts;

public static class SharedData
    {
	public enum SettingsPhotoes
	{
		Logo = 1 , 
		MiddleBanner = 2,          
		LastBanner = 3
	} 

	public const string StateManagementKey = "Cart";
	public const string MainTitle = "Dashboard_X";

  public const string DefaultImageName = "x.png";
	public const string ProfileImageName = "profile.jpg";
	//public const string DummyUserId = "x.png";

	public enum OrderBy
  {
    Ascending, Descending
  }

	public class Status
	{
		public const string Pending = "Pending";
		public const string Approved = "Approved";
		public const string CheckedIn = "CheckedIn";
		public const string Completed = "Completed";
		public const string Cancelled = "Cancelled";
		public const string Refunded = "Refunded";

	}
	public enum SidebarOptions
	{
		Feed , 
		Favourites ,
		Friends , 
		Settings
	}



  
	public static class CustomeClaims
	{
		public static string FullName = "FullName";
	}



}
