
using System.Linq.Expressions;
using Wegoo.Application.Interfaces;

namespace Wegoo.Application.Interfaces;

public interface IStoryRepository : IGenericRepository<Story>
{

	Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);


}
