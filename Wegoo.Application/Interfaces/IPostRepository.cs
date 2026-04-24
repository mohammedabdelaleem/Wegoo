
using System.Linq.Expressions;
using Wegoo.Application.Interfaces;

namespace Wegoo.Application.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{

	Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);


	Task<List<Post>> GetAllUserPostFavouritesAsync(string userId,  CancellationToken cancellationToken);
 

}
