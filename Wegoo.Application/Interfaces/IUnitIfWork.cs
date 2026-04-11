
namespace Wegoo.Application.Interfaces;


public interface IUnitOfWork : IDisposable
    {
    
	
    IPostRepository Post { get; set; }
    ILikeRepository Like { get; set; }
    ICommentRepository Comment { get; set; }
	IFavouriteRepository Favourite { get; set; }



	Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
}

