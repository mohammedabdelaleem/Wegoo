using Wegoo.Application.Interfaces;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Infrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context ;

    public IPostRepository Post { get; set; }
	public ILikeRepository Like { get; set; }
	public ICommentRepository Comment { get; set; }
	public IFavouriteRepository Favourite { get; set; }
	public IReportRepository Report { get; set; }
	public IHiddenPostRepository HiddenPost { get; set; }
	public IStoryRepository Story { get; set; }
	public IHashtagRepository Hashtag { get; set; }
	public IPostHashtagRepository PostHashtag { get; set; }


	public UnitOfWork(AppDbContext context)
	{
		_context = context;

		Post = new PostRepository(_context);
		Like = new LikeRepository(_context);
		Comment = new CommentRepository(_context);
		Favourite = new FavouriteRepository(_context);
		Report = new ReportRepository(_context);
		HiddenPost = new HiddenPostRepository(_context);
		Story = new StoryRepository(_context);
        Hashtag = new HashtagRepository(_context);
        PostHashtag = new PostHashtagRepository(_context);
	}

	public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
	{
		return await _context.SaveChangesAsync(cancellationToken);
	}

	public void Dispose()
	{
		_context.Dispose();
	}

}
