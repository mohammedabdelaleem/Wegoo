
using System.Linq.Expressions;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;
using Wegoo.Utilities.Abstractions.Consts;

namespace Wegoo.Application.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{
	Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);
}
