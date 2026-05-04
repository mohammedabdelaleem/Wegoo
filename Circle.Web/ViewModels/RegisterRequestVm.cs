using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Wegoo.Utilities.Abstractions.RegEx;

namespace Wegoo.Web.ViewModels;

public class RegisterRequestVm
{
	[Required, StringLength(50,MinimumLength =3)]
	public string FullName { get; set; }

	[Required, Length(2, 225), EmailAddress]
	public string Email { get; set; }    // email is the username in my app , if not append the username


	[Required, Length(2, 225)]
	[RegularExpression(RegexPatterns.Password, ErrorMessage = "Password must be at least 8 characters long and include uppercase, lowercase, number, and special character.")]
	public string Password { get; set; } // we can recive the confirmed email also , but we will let this to the frontend 


	[Required]
	[Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
	public string ConfirmedPassword { get; set; }


	[Required, Length(2, 225)]
	public string Phone { get; set; }

	[Required, Length(2, 500)]
	public string Bio { get; set; }


	public string? TempImage { get; set; }


	[ValidateNever]
	public string Role { get; set; }

}
