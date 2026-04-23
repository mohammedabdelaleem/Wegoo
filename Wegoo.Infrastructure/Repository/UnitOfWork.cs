using Wegoo.Application.Interfaces;

namespace Wegoo.Infrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
	private readonly AppDbContext context;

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

		this.context = context;

		Post = new PostRepository(context);
		Like = new LikeRepository(context);
		Comment = new CommentRepository(context);
		Favourite = new FavouriteRepository(context);
		Report = new ReportRepository(context);
		HiddenPost = new HiddenPostRepository(context);
		Story = new StoryRepository(context);
        Hashtag = new HashtagRepository(context);
        PostHashtag = new PostHashtagRepository(context);

	}

	public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
	{
		return await context.SaveChangesAsync(cancellationToken);
	}

	public void Dispose()
	{
		context.Dispose();
	}

}
