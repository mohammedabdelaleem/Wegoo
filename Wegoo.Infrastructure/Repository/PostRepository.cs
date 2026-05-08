using Wegoo.Application.Interfaces;
using Wegoo.Domain.Entities.NessessaryVM;

namespace Wegoo.Infrastructure.Repository;
public class PostRepository : GenericRepository<Post>, IPostRepository
{
	private readonly AppDbContext _context ;

	public PostRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}

    public async Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId, CancellationToken cancellationToken)
    {
        var userFavourites = await _context.Favourites
			    .AsNoTracking()
                .Where(x=>x.UserId == userId && !x.Post.IsDeleted && x.Post.NrOfReports<5)
                .Include(x => x.Post)
                .ThenInclude(x => x.User)
                .OrderByDescending(x => x.CreatedDate)
                .Select(x=>new PostFavouriteCreationVM {Post= x.Post,FavouriteTime= x.CreatedDate })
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
