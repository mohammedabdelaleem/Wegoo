using Wegoo.Domain.DTOs.Admin;

namespace Wegoo.Infrastructure.Services;

/// <summary>Moderation of posts, comments, stories, hashtags and reports.</summary>
public interface IAdminContentService
{
    // posts & reports
    Task<PagedResult<AdminPostRowDto>> GetPostsAsync(PostFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<AdminPostDetailsDto?> GetPostAsync(int postId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SetPostDeletedAsync(int postId, bool deleted, CancellationToken cancellationToken = default);
    Task<ServiceResult> SetPostPrivateAsync(int postId, bool isPrivate, CancellationToken cancellationToken = default);

    /// <summary>Closes all open reports of a post and makes it visible in the feed again.</summary>
    Task<ServiceResult> DismissReportsAsync(int postId, CancellationToken cancellationToken = default);

    // comments
    Task<PagedResult<AdminCommentRowDto>> GetCommentsAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteCommentAsync(int commentId, CancellationToken cancellationToken = default);

    // stories
    Task<PagedResult<AdminStoryRowDto>> GetStoriesAsync(bool includeExpired, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteStoryAsync(int storyId, CancellationToken cancellationToken = default);

    // hashtags
    Task<PagedResult<AdminHashtagRowDto>> GetHashtagsAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteHashtagAsync(int hashtagId, CancellationToken cancellationToken = default);
}

public class AdminContentService(AppDbContext context, IAuditService audit) : IAdminContentService
{
    private readonly AppDbContext _context = context;
    private readonly IAuditService _audit = audit;

    // -----------------------------------------------------------------
    // Posts & reports
    // -----------------------------------------------------------------

    public async Task<PagedResult<AdminPostRowDto>> GetPostsAsync(
        PostFilter filter, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Posts.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(p =>
                (p.Content != null && p.Content.Contains(term)) ||
                p.User.FullName.Contains(term));
        }

        switch (filter.Status?.ToLowerInvariant())
        {
            case "active":
                query = query.Where(p => !p.IsDeleted);
                break;
            case "deleted":
                query = query.Where(p => p.IsDeleted);
                break;
            case "private":
                query = query.Where(p => p.IsPrivate && !p.IsDeleted);
                break;
            case "reported":
                query = query.Where(p => p.Reports.Any(r => !r.IsDeleted));
                break;
        }

        var ordered = filter.Status?.ToLowerInvariant() == "reported"
            ? query.OrderByDescending(p => p.Reports.Count(r => !r.IsDeleted)).ThenByDescending(p => p.CreatedDate)
            : query.OrderByDescending(p => p.CreatedDate);

        return await ordered
            .Select(p => new AdminPostRowDto
            {
                Id = p.Id,
                Content = p.Content,
                ImgName = p.ImgName,
                OwnerId = p.UserId,
                OwnerName = p.User.FullName,
                CreatedDate = p.CreatedDate,
                IsDeleted = p.IsDeleted,
                IsPrivate = p.IsPrivate,
                NrOfReports = p.Reports.Count(r => !r.IsDeleted),
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count
            })
            .ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<AdminPostDetailsDto?> GetPostAsync(int postId, CancellationToken cancellationToken = default)
    {
        var post = await _context.Posts
            .AsNoTracking()
            .Where(p => p.Id == postId)
            .Select(p => new AdminPostRowDto
            {
                Id = p.Id,
                Content = p.Content,
                ImgName = p.ImgName,
                OwnerId = p.UserId,
                OwnerName = p.User.FullName,
                CreatedDate = p.CreatedDate,
                IsDeleted = p.IsDeleted,
                IsPrivate = p.IsPrivate,
                NrOfReports = p.Reports.Count(r => !r.IsDeleted),
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (post is null)
            return null;

        var comments = await _context.Comments
            .AsNoTracking()
            .Where(c => c.PostId == postId)
            .OrderByDescending(c => c.CreatedDate)
            .Take(100)
            .Select(c => new AdminCommentRowDto
            {
                Id = c.Id,
                Content = c.Content,
                UserId = c.UserId,
                UserName = c.User.FullName,
                PostId = c.PostId,
                CreatedDate = c.CreatedDate
            })
            .ToListAsync(cancellationToken);

        var reports = await _context.Reports
            .AsNoTracking()
            .Where(r => r.PostId == postId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedDate)
            .Select(r => new AdminReportRowDto
            {
                ReporterId = r.UserId,
                ReporterName = r.User.FullName,
                Reason = r.Reason,
                ReportedAt = r.CreatedDate
            })
            .ToListAsync(cancellationToken);

        return new AdminPostDetailsDto { Post = post, Comments = comments, Reports = reports };
    }

    public async Task<ServiceResult> SetPostDeletedAsync(int postId, bool deleted, CancellationToken cancellationToken = default)
    {
        var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId, cancellationToken);
        if (post is null)
            return ServiceResult.Fail("Post not found.");

        if (post.IsDeleted == deleted)
            return ServiceResult.Ok(deleted ? "The post was already deleted." : "The post is already visible.");

        post.IsDeleted = deleted;
        post.UpdatedDate = DateTime.UtcNow;

        if (deleted)
        {
            // handled by the moderator's decision: close the open reports of this post
            await _context.Reports
                .Where(r => r.PostId == postId && !r.IsDeleted)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.IsDeleted, true), cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync("Posts", deleted ? "Delete" : "Restore", "Post", postId.ToString(),
            Snippet(post.Content), cancellationToken);

        return ServiceResult.Ok(deleted ? "Post deleted." : "Post restored.");
    }

    public async Task<ServiceResult> SetPostPrivateAsync(int postId, bool isPrivate, CancellationToken cancellationToken = default)
    {
        var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId, cancellationToken);
        if (post is null)
            return ServiceResult.Fail("Post not found.");

        post.IsPrivate = isPrivate;
        post.UpdatedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync("Posts", isPrivate ? "Made private" : "Made public", "Post", postId.ToString(),
            Snippet(post.Content), cancellationToken);

        return ServiceResult.Ok(isPrivate ? "Post is now private." : "Post is now public.");
    }

    public async Task<ServiceResult> DismissReportsAsync(int postId, CancellationToken cancellationToken = default)
    {
        var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId, cancellationToken);
        if (post is null)
            return ServiceResult.Fail("Post not found.");

        var closed = await _context.Reports
            .Where(r => r.PostId == postId && !r.IsDeleted)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.IsDeleted, true), cancellationToken);

        // the feed hides posts once NrOfReports reaches the limit, so it has to go back to 0
        post.NrOfReports = 0;
        post.UpdatedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync("Reports", "Dismiss", "Post", postId.ToString(),
            $"{closed} report(s) dismissed. {Snippet(post.Content)}", cancellationToken);

        return ServiceResult.Ok($"{closed} report(s) dismissed and the post is visible again.");
    }

    // -----------------------------------------------------------------
    // Comments
    // -----------------------------------------------------------------

    public async Task<PagedResult<AdminCommentRowDto>> GetCommentsAsync(
        string? search, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Comments.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.Content.Contains(term) || c.User.FullName.Contains(term));
        }

        return await query
            .OrderByDescending(c => c.CreatedDate)
            .Select(c => new AdminCommentRowDto
            {
                Id = c.Id,
                Content = c.Content,
                UserId = c.UserId,
                UserName = c.User.FullName,
                PostId = c.PostId,
                CreatedDate = c.CreatedDate
            })
            .ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<ServiceResult> DeleteCommentAsync(int commentId, CancellationToken cancellationToken = default)
    {
        var comment = await _context.Comments
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == commentId, cancellationToken);

        if (comment is null)
            return ServiceResult.Fail("Comment not found.");

        var details = $"By {comment.User.FullName} on post {comment.PostId}: {Snippet(comment.Content)}";

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync("Comments", "Delete", "Comment", commentId.ToString(), details, cancellationToken);

        return ServiceResult.Ok("Comment deleted.");
    }

    // -----------------------------------------------------------------
    // Stories
    // -----------------------------------------------------------------

    public async Task<PagedResult<AdminStoryRowDto>> GetStoriesAsync(
        bool includeExpired, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddHours(-24);
        var query = _context.Stories.AsNoTracking().AsQueryable();

        if (!includeExpired)
            query = query.Where(s => s.CreatedDate >= cutoff);

        return await query
            .OrderByDescending(s => s.CreatedDate)
            .Select(s => new AdminStoryRowDto
            {
                Id = s.Id,
                ImgName = s.ImgName,
                UserId = s.UserId,
                UserName = s.User.FullName,
                CreatedDate = s.CreatedDate,
                IsExpired = s.CreatedDate < cutoff
            })
            .ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<ServiceResult> DeleteStoryAsync(int storyId, CancellationToken cancellationToken = default)
    {
        var story = await _context.Stories
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == storyId, cancellationToken);

        if (story is null)
            return ServiceResult.Fail("Story not found.");

        var owner = story.User.FullName;

        // notifications that point to this story
        await _context.Notifications
            .Where(n => n.StoryId == storyId)
            .ExecuteDeleteAsync(cancellationToken);

        _context.Stories.Remove(story);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync("Stories", "Delete", "Story", storyId.ToString(), $"Story of {owner}", cancellationToken);

        return ServiceResult.Ok("Story deleted.");
    }

    // -----------------------------------------------------------------
    // Hashtags
    // -----------------------------------------------------------------

    public async Task<PagedResult<AdminHashtagRowDto>> GetHashtagsAsync(
        string? search, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Hashtags.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().TrimStart('#');
            query = query.Where(h => h.Title.Contains(term));
        }

        return await query
            .OrderByDescending(h => h.Count)
            .ThenBy(h => h.Title)
            .Select(h => new AdminHashtagRowDto
            {
                Id = h.Id,
                Title = h.Title,
                Count = h.Count,
                CreatedDate = h.CreatedDate
            })
            .ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<ServiceResult> DeleteHashtagAsync(int hashtagId, CancellationToken cancellationToken = default)
    {
        var hashtag = await _context.Hashtags.FirstOrDefaultAsync(h => h.Id == hashtagId, cancellationToken);
        if (hashtag is null)
            return ServiceResult.Fail("Hashtag not found.");

        var title = hashtag.Title;

        await _context.PostHashtags
            .Where(ph => ph.HashtagId == hashtagId)
            .ExecuteDeleteAsync(cancellationToken);

        _context.Hashtags.Remove(hashtag);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync("Hashtags", "Delete", "Hashtag", hashtagId.ToString(), title, cancellationToken);

        return ServiceResult.Ok($"#{title.TrimStart('#')} removed.");
    }

    // -----------------------------------------------------------------

    private static string Snippet(string? text, int max = 120)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "(no text)";

        text = text.Trim();
        return text.Length <= max ? text : text[..max] + "…";
    }
}
