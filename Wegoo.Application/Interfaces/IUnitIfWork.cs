
namespace Wegoo.Application.Interfaces;


public interface IUnitOfWork : IDisposable
    {
    
	
    IPostRepository Post { get; set; }
    ILikeRepository Like { get; set; }
    ICommentRepository Comment { get; set; }
	IFavouriteRepository Favourite { get; set; }

	IReportRepository Report { get; set; }
	IHiddenPostRepository HiddenPost { get; set; }
	IStoryRepository Story { get; set; }
    IHashtagRepository Hashtag { get; set; }
    IPostHashtagRepository PostHashtag { get; set; }




	Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
}

