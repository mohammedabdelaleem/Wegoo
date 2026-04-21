namespace Wegoo.Infrastructure.Repository;
public class HashtagRepository : GenericRepository<Hashtag>, IHashtagRepository
{
	private readonly AppDbContext _context ;

	public HashtagRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

}
