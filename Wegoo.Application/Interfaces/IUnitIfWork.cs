
namespace Wegoo.Application.Interfaces;


public interface IUnitOfWork : IDisposable
    {
    
	
    IPostRepository Post { get; set; }



    Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
}

