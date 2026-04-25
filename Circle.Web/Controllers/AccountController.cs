using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Wegoo.Domain.Entities;
using Wegoo.Infrastructure.Persistance;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.ViewModels;

namespace Wegoo.Web.Controllers;

[Authorize]
public class AccountController(
    UserManager<ApplicationUser> userManager,
    IFileService fileService,
    AppDbContext appDbContext) : BaseController(userManager)
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IFileService _fileService = fileService;
    private readonly AppDbContext _context = appDbContext;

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfileInfo(
        UpdateProfileVM updateProfile,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.GetUserId();
        var user = await _userManager.FindByIdAsync(userId);

        // safer mapping (recommended)
        //user.FullName = updateProfile.FullName;
        //user.UserName = updateProfile.UserName;
        //user.Email = updateProfile.Email;
        //user.Bio = updateProfile.Bio;

        updateProfile.Adapt(user);

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new
        {
            success = true,
            message = "Profile updated successfully"
        });
    }
}
