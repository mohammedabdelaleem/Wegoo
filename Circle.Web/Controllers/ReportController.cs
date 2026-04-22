using Microsoft.AspNetCore.Mvc;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Web.Controllers;

public class ReportController(
      IUnitOfWork unitOfWork,
      UserManager<ApplicationUser> userManager,
      IFileService fileService) : BaseController(userManager)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    //private readonly IFileService _fileService = fileService;




    [HttpPost]
    public async Task<IActionResult> AddPostReport(PostReportVM postReportVM, CancellationToken cancellationToken = default)
    {

        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

        var post = await _unitOfWork.Post.GetAsync(x => x.Id == postReportVM.PostId, cancellationToken: cancellationToken);

        if (post is null)
            return BadRequest();

        // Prevent duplicate report
        var existingReport = await _unitOfWork.Report.GetAsync(
            x => x.UserId == userId && x.PostId == postReportVM.PostId,
            cancellationToken: cancellationToken);

        if (existingReport is not null)
        {
            return Ok(new
            {
                alreadyReported = true,
                message = "You already reported this post"
            });
        }


        // Add report record
        var report = new Report
        {
            UserId = userId,
            PostId = postReportVM.PostId,
            Reason = postReportVM.Reason
        };

        await _unitOfWork.Report.SaveAsync(report, user.FullName, cancellationToken);


        // Increase counter
        post.NrOfReports += 1;
        await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken);


        // Hide post for this user
        var hiddenPost = new HiddenPost
        {
            UserId = userId,
            PostId = postReportVM.PostId
        };

        await _unitOfWork.HiddenPost.SaveAsync(hiddenPost, user.FullName, cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);

        return Ok(new
        {
            success = true,
            message = "Post reported successfully 🚫"
        });

    }


}

