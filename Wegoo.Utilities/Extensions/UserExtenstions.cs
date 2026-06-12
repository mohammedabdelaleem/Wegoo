using System.Security.Claims;
using Wegoo.Utilities.Abstractions.Consts;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Utilities.Extensions;

public static class UserExtenstions
{
	public static string? GetUserId(this ClaimsPrincipal user) =>
		user.FindFirstValue(ClaimTypes.NameIdentifier);

	public static string? GetUserFullname(this ClaimsPrincipal user) =>
		user.FindFirstValue(CustomeClaims.FullName);

	public static string? GetUserImageName(this ClaimsPrincipal user) =>
		user.FindFirstValue(CustomeClaims.ImageName) ?? "profile.jpg"; 
}
