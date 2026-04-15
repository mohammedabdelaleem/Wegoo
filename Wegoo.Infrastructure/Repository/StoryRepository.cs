using Wegoo.Application.Interfaces;

namespace Wegoo.Infrastructure.Repository;
public class StoryRepository : GenericRepository<Story>, IStoryRepository
{
	private readonly AppDbContext _context ;

	public StoryRepository(AppDbContext context):base(context)
	{
		this._context = context;
	}
	
	// custome for this service 

	public async Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken)
	{
		var item = await GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

		return (item != null && !string.IsNullOrEmpty(item.ImgName)) ?
					 item.ImgName : "x.png";
	}


}
