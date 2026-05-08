
using System.Linq.Expressions;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.Entities.NessessaryVM;

namespace Wegoo.Application.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{

	Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);


	Task<List<PostFavouriteCreationVM>> GetAllUserPostFavouritesAsync(string userId,  CancellationToken cancellationToken);
 

}
