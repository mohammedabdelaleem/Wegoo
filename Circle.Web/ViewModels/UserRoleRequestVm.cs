using System.Runtime.InteropServices;

namespace Wegoo.Web.ViewModels;

public class UserRoleRequestVm
{
	[Required]
	[Display(Name = "User Id")]
	public string UserId { get; set; }


	[Required]
	[Display(Name = "Role Name")]
	public string RoleName { get; set; }

}
