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
		private readonly UserManager<ApplicationUser> _userManager = userManager;
		private readonly IFileService _fileService = fileService;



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


		[HttpPost]
		public async Task<IActionResult> CreatePost(PostVM postVM, CancellationToken cancellationToken = default)
		{
			if (postVM.Content is null && postVM.Image is null)
			{
				TempData["error"] = "At least provide Post Content 🤚";

			//	var homeVmm = await FillHomeVM(cancellationToken);
				return RedirectToAction(nameof(Index));
			}

			var userId = User.GetUserId()!;
			var user = await _userManager.FindByIdAsync(userId)!;

			var post = new Post
			{
				Content = postVM.Content,
				UserId = userId,
			};
			// CreatedDate , CreatedBy at save method

			// ImgName
			if (postVM.Image != null && postVM.Image.Length > 0)
			{
				if (postVM.Image.ContentType.Contains("image"))
				{
					post.ImgName = await _fileService.UploadImageAsync(postVM.Image, "Posts", cancellationToken: cancellationToken);

				}
			}

            await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken); // we need to ensure saving the post into db for getting the new id to use it at hastag


            // increae the hashtag(s)
            if (!string.IsNullOrEmpty(post.Content))
            {
                var postHashtags = post.Content.GetHashtags();

                foreach (var hashtag in postHashtags)
                {
                    var hashtagDB = await _unitOfWork.Hashtag.GetAsync(x => x.Title == hashtag, cancellationToken: cancellationToken);
                    if (hashtagDB is not null)
                    {
                        hashtagDB.Count++;
                    }
                    else
                    {
						var newHashtag = new Hashtag
						{
							Title = hashtag,
							Count = 1
						};
                        await _unitOfWork.Hashtag.SaveAsync(newHashtag, user.FullName, cancellationToken: cancellationToken);
                    }
                }


            }



            await _unitOfWork.CompleteAsync(cancellationToken);

			// this will send the homeVm at query parameter ?homeVM=...
			//var homeVm = await FillHomeVM(cancellationToken);
			//return RedirectToAction(nameof(Index), homeVm);

			//Let Index() handle everything
			return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveHidePost(int id, CancellationToken cancellationToken = default) // id not post id because of the deleteItem js ajax call
        {
            // if the post owner remove 
            // else only hide

            var userId = User.GetUserId()!;
            var user = await _userManager.FindByIdAsync(userId);

            var post = await _unitOfWork.Post.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

            if (post == null)
                return BadRequest();

            if (post.UserId == userId) // owner : remove
            {
                post.IsDeleted = true;
                await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken);

                // decrease post hashtags
                if (!string.IsNullOrEmpty(post.Content))
                {
                    var postHashtags = post.Content.GetHashtags();

                    foreach (var hashtag in postHashtags)
                    {
                        var hashtagDB = await _unitOfWork.Hashtag.GetAsync(x => x.Title == hashtag, cancellationToken: cancellationToken);
                        if (hashtagDB is not null)
                        {
                            if (hashtagDB.Count == 1)
                            {
                                _unitOfWork.Hashtag.Remove(hashtagDB);
                            }
                            else
                            {
                                hashtagDB.Count--;
                                await _unitOfWork.Hashtag.SaveAsync(hashtagDB, user.FullName, cancellationToken: cancellationToken);
                            } // todo: we need to handle the post counter with this ajax call
                        }
                    }


                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                return Ok(new
                {
                    success = true,
                    action = "deleted",
                    message = "Post deleted"
                });
            }
            else // non-owner : hide 
            {
                var exists = await _unitOfWork.HiddenPost.GetAsync(x => x.UserId == userId && x.PostId == id, cancellationToken: cancellationToken);
                if (exists == null)
                {
                    exists = new HiddenPost
                    {
                        PostId = id,
                        UserId = userId,
                    };

                    await _unitOfWork.HiddenPost.SaveAsync(exists, user.FullName, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                }


                return Ok(new
                {
                    success = true,
                    action = "hidden",
                    message = "Post hidden"
                });
            }
        }


        [HttpPost]
		public async Task<IActionResult> TogglePostLike(PostLikeVM postLikeVM, CancellationToken cancellationToken = default)
		{
			var userId = User.GetUserId()!;
			var user = await _userManager.FindByIdAsync(userId);

			var like = await _unitOfWork.Like.GetAsync(l => l.UserId == userId && l.PostId == postLikeVM.PostId, cancellationToken: cancellationToken);

			if (like is not null)
			{
				_unitOfWork.Like.Remove(like);
			}
			else
			{

				var newLike = new Like
				{
					PostId = postLikeVM.PostId,
					UserId = userId,

				};

				await _unitOfWork.Like.SaveAsync(newLike, user.FullName, cancellationToken);
			}

			await _unitOfWork.CompleteAsync(cancellationToken);

			var post = await _unitOfWork.Post.GetAsync(x => x.Id == postLikeVM.PostId
			,
			 include: q => q.Include(x => x.Likes)
			, cancellationToken: cancellationToken);
			return PartialView("_LikeAction", post);
		}



		[HttpPost]
		public async Task<IActionResult> AddComment(CommentVM commentVM, CancellationToken cancellationToken = default)
		{
			if (!ModelState.IsValid)
				return BadRequest();

			var userId = User.GetUserId()!;
			var user = await _userManager.FindByIdAsync(userId);

			var comment = new Comment
			{
				Content = commentVM.Content,
				PostId = commentVM.PostId,
				UserId = userId,
				User = user,
				CreatedDate = DateTime.UtcNow
			};

			await _unitOfWork.Comment.SaveAsync(comment, user.FullName, cancellationToken);
			await _unitOfWork.CompleteAsync(cancellationToken);

			return PartialView("_SingleComment", comment);
		}

		public async Task<IActionResult> GetPostComments(int postId, CancellationToken cancellationToken)
		{
			var comments = await _unitOfWork.Comment.GetAllAsync(
				 c => c.PostId == postId,
				include: q => q.Include(x => x.User),
				orderByExpression: x => x.CreatedDate,
				order: SharedData.OrderBy.Ascending,
				cancellationToken: cancellationToken
			);

			return PartialView("_CommentsList", comments);
		}



		[HttpGet]
		public async Task<IActionResult> GetRecentComments(int postId) // handling using js 'caching not server side again'
		{
			var comments = await _unitOfWork.Comment
				.GetAllAsync(c => c.PostId == postId, include: q => q.Include(x => x.User),
							 orderByExpression: x => x.CreatedDate, order: SharedData.OrderBy.Descending);

			var last3 = comments.Take(3).OrderBy(c => c.CreatedDate); // ascending for display
			return PartialView("_CommentsList", last3);
		}


	
		[HttpPost]
		public async Task<IActionResult> RemovePostComment(int commentId, CancellationToken cancellationToken = default)
		{

			var commentDb = await _unitOfWork.Comment.GetAsync(x => x.Id == commentId, cancellationToken: cancellationToken);

			if (commentDb is not null)
			{
				// get post before removing the comment 
				var postWithComments = await _unitOfWork.Post.GetAsync(
							x => x.Id == commentDb.PostId,
							include: q => q
								.Include(x => x.Comments)
								.ThenInclude(c => c.User),
							cancellationToken: cancellationToken);

				if (postWithComments == null)
					return BadRequest();


				_unitOfWork.Comment.Remove(commentDb);
				await _unitOfWork.CompleteAsync(cancellationToken);

				return PartialView("_CommentsPostContainer", postWithComments);
			}
			else
			{
				//var posts = await _unitOfWork.Post.GetAllAsync(include: q => q.Include(x => x.User),
				//		 orderByExpression: x => x.CreatedDate, order: SharedData.OrderBy.Descending, cancellationToken: cancellationToken);
				//var homeVm = new HomeVM { Posts = posts };

				return RedirectToAction(nameof(Index));
			}


		}


		public async Task<ActionResult<int>> GetPostCommentCountAsync(int postId, CancellationToken cancellationToken = default) =>
			 await _unitOfWork.Comment.CountAsync(x => x.PostId == postId, cancellationToken: cancellationToken);


		[HttpPost]
		public async Task<IActionResult> TogglePostFavourite(PostFavouriteVM postFavouriteVM, CancellationToken cancellationToken = default)
		{
			var userId = User.GetUserId()!;
			var user = await _userManager.FindByIdAsync(userId);

			var favouriteRecord = await _unitOfWork.Favourite.GetAsync(
				x => x.UserId == userId && x.PostId == postFavouriteVM.PostId, cancellationToken: cancellationToken);

			if (favouriteRecord is not null)
			{
				_unitOfWork.Favourite.Remove(favouriteRecord);
			}
			else
			{

				var newFavouriteRecord = new Favourite
				{
					UserId = userId,
					PostId = postFavouriteVM.PostId,

				};

				await _unitOfWork.Favourite.SaveAsync(newFavouriteRecord, user.FullName, cancellationToken: cancellationToken);
			}
			await _unitOfWork.CompleteAsync(cancellationToken);

			return Ok(new { isFavourite = favouriteRecord == null });
		}

		[HttpPost]
		public async Task<IActionResult> TogglePostVisability(int postId, CancellationToken cancellationToken = default)
		{
			var userId = User.GetUserId()!;
			var user = await _userManager.FindByIdAsync(userId);

			var post = await _unitOfWork.Post.GetAsync(
				x => x.Id == postId, cancellationToken: cancellationToken);

			if (post is null)
				return BadRequest();

			post.IsPrivate = !post.IsPrivate;

			await _unitOfWork.Post.SaveAsync(post, user.FullName, cancellationToken: cancellationToken);
			await _unitOfWork.CompleteAsync(cancellationToken);

			return Ok(new
			{
				isPrivate = post.IsPrivate,
				message = post.IsPrivate ? "Post is now Private 🔒" : "Post is now Public 🌍"
			});
		}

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



			var activeStoriesForCurrentUser = await _unitOfWork.Story.GetAllAsync(
						x => x.CreatedDate >= DateTime.UtcNow.AddHours(-24)
							&& x.UserId == userId, cancellationToken: cancellationToken,
						include: q => q.Include(x => x.User));


            //  Return single story UI

            var latestStory = activeStoriesForCurrentUser
				.OrderByDescending(x => x.CreatedDate)
				.FirstOrDefault();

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
				x=>x.UserId == userId && x.CreatedDate >= DateTime.UtcNow.AddHours(-24),
				include:q=>q.Include(x=>x.User),
				orderByExpression: x=>x.CreatedDate,
				order:SharedData.OrderBy.Descending,
				cancellationToken:cancellationToken);

		        return PartialView("_StoryCarousel", stories);
        
        }



        public IActionResult NotFound() => View("~/Views/Shared/NotFound.cshtml");
	}
}
