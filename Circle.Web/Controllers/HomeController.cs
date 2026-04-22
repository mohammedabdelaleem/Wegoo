using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting;
using System.Reflection.Metadata;
using System.Threading;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.Entities;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.Controllers;
using Wegoo.Web.ViewModels;

namespace Circle.Web.Controllers
{

	[Authorize]
	public class HomeController(
	  IUnitOfWork unitOfWork,
	  UserManager<ApplicationUser> userManager,
	  IFileService fileService) : BaseController(userManager)
	{
		private readonly IUnitOfWork _unitOfWork = unitOfWork;
		//private readonly UserManager<ApplicationUser> _userManager = userManager;
		//private readonly IFileService _fileService = fileService;



		private async Task<HomeVM> FillHomeVM(CancellationToken cancellationToken=default)
		{
			var userId = User.GetUserId()!;

			var hiddenPostsForTheSigninUser = (await _unitOfWork.HiddenPost.GetAllAsync(
			x => x.UserId == userId,
			cancellationToken: cancellationToken))
			.Select(x => x.PostId).ToList();

			var posts = await _unitOfWork.Post.GetAllAsync(
			 predicate:
				p => (!p.IsPrivate || p.UserId == userId)
				 &&
				 (!p.IsDeleted)
				 &&
				 (!hiddenPostsForTheSigninUser.Contains(p.Id))
				 &&
				 (p.NrOfReports < 5), // >= 5 hide for all users

		   include: q => q.Include(x => x.User)
					   .Include(x => x.Likes)
					   .Include(x => x.Favourites)
					   .Include(x => x.Comments.OrderByDescending(c => c.CreatedDate))
						.ThenInclude(x => x.User),

		   orderByExpression: x => x.CreatedDate, order: SharedData.OrderBy.Descending
			,
		   cancellationToken: cancellationToken);

			var activeStories = _unitOfWork.Story.GetQueryable()
			.Where(x => x.CreatedDate >= DateTime.UtcNow.AddHours(-24))
			.Include(x => x.User)
			.AsEnumerable() // only here switch to memory
			.GroupBy(x => x.UserId)
			.Select( g => new UserStoriesVM
			{
				UserId = g.Key,
				User =g.First().User,
				Stories = g.OrderBy(x => x.CreatedDate).ToList()
			})
			.ToList();

			return new HomeVM { Posts = posts, Stories = activeStories };
		}

		public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
		{
			var homeVm = await FillHomeVM(cancellationToken);
			return View(homeVm);
		}



        public IActionResult NotFound() => View("~/Views/Shared/NotFound.cshtml");
	}
}
