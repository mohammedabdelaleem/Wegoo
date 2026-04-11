namespace Wegoo.Infrastructure.Repository;
public class FavouriteRepository : GenericRepository<Favourite>, IFavouriteRepository
{
	private readonly AppDbContext _context ;

	public FavouriteRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

}
