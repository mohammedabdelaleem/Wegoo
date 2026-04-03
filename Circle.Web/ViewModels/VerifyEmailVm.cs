namespace Wegoo.Web.ViewModels;

public class VerifyEmailVm
{

	[Required, EmailAddress]
	public string Email { get; set; }
}
