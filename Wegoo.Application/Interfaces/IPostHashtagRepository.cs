
using System.Linq.Expressions;
using Wegoo.Application.Interfaces;

namespace Wegoo.Application.Interfaces;

public interface IPostHashtagRepository : IGenericRepository<PostHashtag>
{
    Task Remove(int postId, int hastagId, CancellationToken cancellationToken = default);
}
