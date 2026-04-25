using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Wegoo.Domain.Entities;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.ViewModels;

namespace Wegoo.Web.Controllers;

[Authorize]
public class AccountController(
    UserManager<ApplicationUser> userManager,
    IFileService fileService) : BaseController(userManager)
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IFileService _fileService = fileService;

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId()!;
        var user= (await _userManager.FindByIdAsync(userId));

        var updatedUserProfileVm = user.Adapt<UpdateProfileVM>();


        return View(updatedUserProfileVm);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeProfileImage(
     IFormFile image,
     CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var user = await _userManager.FindByIdAsync(userId);

        if (image == null || image.Length == 0)
            return BadRequest("No file uploaded");

        if (!image.ContentType.StartsWith("image/"))
            return BadRequest("Invalid file type");

        user.ImageName = await _fileService.UploadImageAsync(
            image: image,
            savedFolderName: "Users",
            oldFileName: user.ImageName,
            cancellationToken: cancellationToken);

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { success = true });
    }
}
