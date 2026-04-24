using Wegoo.Application.Interfaces;

namespace Wegoo.Infrastructure.Repository;
public class PostRepository : GenericRepository<Post>, IPostRepository
{
	private readonly AppDbContext _context ;

	public PostRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

    public async Task<List<Post>> GetAllUserPostFavouritesAsync(string userId, CancellationToken cancellationToken)
    {
        var userFavourites = await _context.Favourites
			.Include(x=>x.Post)
				.Where(x=>x.UserId == userId && !x.Post.IsDeleted && x.Post.NrOfReports<5) 
				.Include(x=>x.Post)
				.Select(x=>x.Post)
				.Include(x=>x.User)
				.ToListAsync(cancellationToken) ?? [];

		return userFavourites;
    }

    // custome for this service 

    public async Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken)
	{
		var item = await GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

		return (item != null && !string.IsNullOrEmpty(item.ImgName)) ?
					 item.ImgName : "x.png";

	}


}
