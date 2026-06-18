using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Repository;
using Wegoo.Utilities.Extensions;
//using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Web.Controllers;

[Authorize]
public class StoryController
    (
      IUnitOfWork unitOfWork,
      UserManager<ApplicationUser> userManager,
      IFileService fileService,
      INotificationService notificationService) : BaseController(userManager)
{

    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    //private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IFileService _fileService = fileService;
    private readonly INotificationService _notificationService = notificationService;

    [HttpPost]
    public async Task<IActionResult> CreateStory(StoryVM storyVM, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId()!;
        var user = await _userManager.FindByIdAsync(userId);

        if (storyVM.Image == null || storyVM.Image.Length == 0)
            return BadRequest("Invalid image");

        if (!storyVM.Image.ContentType.Contains("image"))
            return BadRequest("Only images allowed");

        var imageName = await _fileService.UploadImageAsync(
            storyVM.Image, "Stories", cancellationToken: cancellationToken);

        var story = new Story
        {
            UserId = userId,
            ImgName = imageName,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Story.SaveAsync(story, user.FullName, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

       
        // todo: i need to add DB trigger for removing stories after 1 day ago
        var activeStoriesForCurrentUser = await _unitOfWork.Story.GetAllAsync(
                    x => x.CreatedDate >= DateTime.UtcNow.AddHours(-24)
                        && x.UserId == userId, cancellationToken: cancellationToken,
                    include: q => q.Include(x => x.User));


        //  Return single story UI

        var latestStory = activeStoriesForCurrentUser
            .OrderByDescending(x => x.CreatedDate)
            .FirstOrDefault();



        // notification for adding new story

        var notificationDto = new NotificationDto
        {
            //RecieverId = user.Id,
            SenderId = userId,
            SenderFullName = user.FullName,
            SenderImageName = user.ImageName,
            CreateAt = DateTime.UtcNow,
            Type = NotificationTypes.Story,
            Message = _notificationService.GenerateMessage(NotificationTypes.Story),
            StoryId = story.Id,
        };
        await _notificationService.SendNotificationIntoFriendsAsync(user.Id, notificationDto, cancellationToken);




        var vm = new UserStoriesVM
        {
            UserId = userId,
            User = user,
            Stories = new List<Story> { latestStory }
        };

        return PartialView("_SingleStory", vm);
    }


    public async Task<IActionResult> GetUserStories(string userId, CancellationToken cancellationToken = default)
    {

        var stories = await _unitOfWork.Story.GetAllAsync(
            x => x.UserId == userId && x.CreatedDate >= DateTime.UtcNow.AddHours(-24),
            include: q => q.Include(x => x.User),
            orderByExpression: x => x.CreatedDate,
            order: SharedData.OrderBy.Descending,
            cancellationToken: cancellationToken);

        stories = stories.Count > 0 ? stories : new List<Story>();
        return PartialView("_StoryCarousel", stories);

    }


}
