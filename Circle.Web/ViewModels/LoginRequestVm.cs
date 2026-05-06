
using Wegoo.Utilities.Abstractions.RegEx;

namespace Wegoo.Web.ViewModels;

public class LoginRequestVm
{
	[Required]
	[EmailAddress]
	public string Email { get; set; }

	[Required]
	[RegularExpression(RegexPatterns.Password)]
	public string Password { get; set; }


	public  bool RememberMe { get; set; }


}
