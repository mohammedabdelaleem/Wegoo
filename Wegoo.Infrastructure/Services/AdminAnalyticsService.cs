using Wegoo.Domain.DTOs.Admin;

namespace Wegoo.Infrastructure.Services;

public interface IAdminAnalyticsService
{
    Task<OverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default);

    /// <summary>One point per day for the last <paramref name="days"/> days (days with no activity are returned as 0).</summary>
    Task<List<DailyPoint>> GetDailySeriesAsync(AnalyticsMetric metric, int days, CancellationToken cancellationToken = default);
}

public class AdminAnalyticsService(AppDbContext context) : IAdminAnalyticsService
{
    private readonly AppDbContext _context = context;

    public async Task<OverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        // DbContext is not thread-safe: queries run one after another on purpose.
        var now = DateTime.UtcNow;
        var nowOffset = DateTimeOffset.UtcNow;
        var today = now.Date;

        return new OverviewDto
        {
            TotalUsers = await _context.Users.CountAsync(cancellationToken),

            NewUsersLast7Days = await _context.Users
                .CountAsync(u => u.CreatedAt >= now.AddDays(-7), cancellationToken),

            BannedUsers = await _context.Users
                .CountAsync(u => u.LockoutEnd != null && u.LockoutEnd > nowOffset, cancellationToken),

            TotalPosts = await _context.Posts
                .CountAsync(p => !p.IsDeleted, cancellationToken),

            PostsToday = await _context.Posts
                .CountAsync(p => !p.IsDeleted && p.CreatedDate >= today, cancellationToken),

            TotalComments = await _context.Comments.CountAsync(cancellationToken),

            ActiveStories = await _context.Stories
                .CountAsync(s => s.CreatedDate >= now.AddHours(-24), cancellationToken),

            OpenReportedPosts = await _context.Reports
                .Where(r => !r.IsDeleted)
                .Select(r => r.PostId)
                .Distinct()
                .CountAsync(cancellationToken)
        };
    }

    public async Task<List<DailyPoint>> GetDailySeriesAsync(
        AnalyticsMetric metric,
        int days,
        CancellationToken cancellationToken = default)
    {
        days = Math.Clamp(days, 7, 90);

        var start = DateTime.UtcNow.Date.AddDays(-(days - 1));

        // only the dates are loaded; grouping happens in memory (a few thousand dates at most)
        List<DateTime> dates = metric switch
        {
            AnalyticsMetric.Users => await _context.Users
                .Where(x => x.CreatedAt >= start)
                .Select(x => x.CreatedAt)
                .ToListAsync(cancellationToken),

            AnalyticsMetric.Posts => await _context.Posts
                .Where(x => !x.IsDeleted && x.CreatedDate >= start)
                .Select(x => x.CreatedDate)
                .ToListAsync(cancellationToken),

            AnalyticsMetric.Comments => await _context.Comments
                .Where(x => x.CreatedDate >= start)
                .Select(x => x.CreatedDate)
                .ToListAsync(cancellationToken),

            AnalyticsMetric.Likes => await _context.Likes
                .Where(x => x.CreatedDate >= start)
                .Select(x => x.CreatedDate)
                .ToListAsync(cancellationToken),

            AnalyticsMetric.Reports => await _context.Reports
                .Where(x => x.CreatedDate >= start)
                .Select(x => x.CreatedDate)
                .ToListAsync(cancellationToken),

            _ => []
        };

        var perDay = dates
            .GroupBy(d => d.Date)
            .ToDictionary(g => g.Key, g => g.Count());

        return Enumerable.Range(0, days)
            .Select(i =>
            {
                var date = start.AddDays(i);
                return new DailyPoint
                {
                    Date = date,
                    Count = perDay.TryGetValue(date, out var count) ? count : 0
                };
            })
            .ToList();
    }
}
