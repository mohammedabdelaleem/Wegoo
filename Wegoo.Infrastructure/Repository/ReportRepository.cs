namespace Wegoo.Infrastructure.Repository;
public class ReportRepository : GenericRepository<Report>, IReportRepository
{
	private readonly AppDbContext _context ;

	public ReportRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

	
}
	