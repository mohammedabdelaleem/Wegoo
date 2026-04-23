namespace Wegoo.Infrastructure.Repository;
public class PostHashtagRepository : GenericRepository<PostHashtag>, IPostHashtagRepository
{
	private readonly AppDbContext _context ;

	public PostHashtagRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

}
