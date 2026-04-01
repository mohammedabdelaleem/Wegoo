namespace Wegoo.Infrastructure.Repository;
public class LikeRepository : GenericRepository<Like>, ILikeRepository
{
	private readonly AppDbContext _context ;

	public LikeRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

}
