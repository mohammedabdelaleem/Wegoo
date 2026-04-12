namespace Wegoo.Infrastructure.Repository;
public class HiddenPostRepository : GenericRepository<HiddenPost>, IHiddenPostRepository
{
	private readonly AppDbContext _context ;

	public HiddenPostRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

}
