namespace Wegoo.Mvc.ViewModels;

public class VerifyEmailVm
{

	[Required, EmailAddress]
	public string Email { get; set; }
}
