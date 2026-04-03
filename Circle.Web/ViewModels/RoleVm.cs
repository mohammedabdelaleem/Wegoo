

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Wegoo.Web.ViewModels;
public class RoleVm
{
	[ValidateNever]
	public string Id { get; set; }
	[Required,MinLength(3)]
	public string Name { get; set; }
	public bool IsDefault { get; set; }
}
