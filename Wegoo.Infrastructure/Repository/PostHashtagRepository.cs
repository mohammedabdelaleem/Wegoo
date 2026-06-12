namespace Wegoo.Infrastructure.Repository;
public class PostHashtagRepository : GenericRepository<PostHashtag>, IPostHashtagRepository
{
	private readonly AppDbContext _context ;

	public PostHashtagRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

	public async Task Remove(int postId , int hastagId,CancellationToken cancellationToken=default)
	{
		var postHastag = await _context.PostHashtags
			.Where(x => x.PostId == postId && x.HashtagId == hastagId)
			.SingleOrDefaultAsync(cancellationToken);

		if(postHastag is not null)
		_context.Remove(postHastag);
	}

}
