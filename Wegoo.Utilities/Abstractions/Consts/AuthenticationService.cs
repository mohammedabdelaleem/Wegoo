using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Wegoo.Domain.Entities;

namespace Wegoo.Utilities.Abstractions.Consts;
public class AuthenticationService
{
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly SignInManager<ApplicationUser> _signInManager;

	public AuthenticationService(
		UserManager<ApplicationUser> userManager,
		SignInManager<ApplicationUser> signInManager)
	{
		_userManager = userManager;
		_signInManager = signInManager;
	}

	public async Task UpdateUserClaimsAsync(ApplicationUser user)
	{
		var existingClaims = await _userManager.GetClaimsAsync(user);

		var fullNameClaim = existingClaims
			.FirstOrDefault(x => x.Type == SharedData.CustomeClaims.FullName);

		if (fullNameClaim == null)
		{
			await _userManager.AddClaimAsync(
				user,
				new Claim(SharedData.CustomeClaims.FullName, user.FullName)
			);
		}
		else if (fullNameClaim.Value != user.FullName)
		{
			await _userManager.ReplaceClaimAsync(
				user,
				fullNameClaim,
				new Claim(SharedData.CustomeClaims.FullName, user.FullName)
			);
		}

		// VERY IMPORTANT
		await _signInManager.RefreshSignInAsync(user);
	}
}