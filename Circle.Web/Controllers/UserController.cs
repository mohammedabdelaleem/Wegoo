using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using Wegoo.Application.Interfaces;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Controllers;

[Authorize]
public class UserController(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager,
    IUserService userService,
    IFriendshipService friendshipService,
    IFollowService followService) : BaseController(userManager)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IUserService _userService = userService;
    private readonly IFriendshipService _friendshipService = friendshipService;
    private readonly IFollowService _followService = followService;

    public async Task<IActionResult> Details(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var signinUserId = HttpContext.Items["CurrentUserId"] as string;

        
        var user = await _userService.GetAsync(
            x => x.Id == userId,
            cancellationToken: cancellationToken);

        if (user == null)
            return NotFound();

        
        // i can do this separatly inside user service but i prefere this option i did it before 
        var hiddenPostsForSigninUser = (await _unitOfWork.HiddenPost.GetAllAsync(
            x => x.UserId == signinUserId,
            cancellationToken: cancellationToken))
            .Select(x => x.PostId)
            .ToList();

        
        var userPosts = await _unitOfWork.Post.GetAllAsync(
            predicate: p =>
                p.UserId == userId
                &&
                (!p.IsPrivate || p.UserId == signinUserId)
                &&
                !p.IsDeleted
                &&
                !hiddenPostsForSigninUser.Contains(p.Id)
                &&
                p.NrOfReports < 5,

            include: q => q
                .Include(p => p.User)
                .Include(p => p.Likes)
                .Include(p => p.Favourites)
                .Include(p => p.Comments
                    .OrderByDescending(c => c.CreatedDate))
                    .ThenInclude(c => c.User)
                ,

            orderByExpression: x => x.CreatedDate,
            order: SharedData.OrderBy.Descending,

            cancellationToken: cancellationToken);

        var allFriends = await _friendshipService.GetAllFriendshipsAsync(cancellationToken);

        var userfriends = await _friendshipService
                        .GetAllFriendsForUserAsync(userId, allFriends);

        var userFriendsImages = userfriends.Select(x => new UserImageVm
        {
            UserId = x.UserId,
            ImageName = x.ImageName
        }).ToList();


        var userFollowers = await _followService.GetFollowersAsync(userId, allFriends, cancellationToken);
        var userFollowersImages= userFollowers.Select(x => new UserImageVm
        {
            UserId = x.UserId,
            ImageName = x.ImageName
        }).ToList();

        // is following 
        //follower  following 

        var isFollowing = await _followService.IsFollowingAsync(signinUserId,userId); 
        
        var vm = new UserDetailsVM
        {
            User = user,
            Posts = userPosts,
            FrinedsImages = userFriendsImages,
            FollowersImages = userFollowersImages,
            IsFollowing = await _followService.IsFollowingAsync(signinUserId, userId),
            FollowersCount = await _followService.GetFollowersCountAsync(user.Id),
            FollowingsCount = await _followService.GetFollowingCountAsync(user.Id)
            
        };

        return View(vm);
    }
}