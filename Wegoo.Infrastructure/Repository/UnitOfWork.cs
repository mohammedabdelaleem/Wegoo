namespace Wegoo.Infrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
  private readonly AppDbContext context;

  public IPostRepository Post { get; set; }
  public ILikeRepository Like { get; set; }

  public UnitOfWork(AppDbContext context)
  {

    this.context = context;

    Post = new PostRepository(context);
    Like = new LikeRepository(context);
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
