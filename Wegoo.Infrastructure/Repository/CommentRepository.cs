namespace Wegoo.Infrastructure.Repository;
public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
	private readonly AppDbContext _context ;

	public CommentRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

}
