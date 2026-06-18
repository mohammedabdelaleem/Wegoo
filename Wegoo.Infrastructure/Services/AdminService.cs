
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wegoo.Infrastructure.Services;

public class AdminService(AppDbContext context) : IAdminService
{
    private readonly AppDbContext _context = context;

    // Get => Reported Posts => click on Any one of them => show its Reports [Reasons].
    //public async Task<List<Post>> GetReportedPostsAsync(CancellationToken cancellationToken = default)
    //{
    //    var reportedPosts = await _context.Posts
    //        .Where(x=>(!x.IsDeleted)
    //            &&
    //            (x.NrOfReports >= SharedData.MaxNumberOfReports))
    //        .Include()
    //}
}
