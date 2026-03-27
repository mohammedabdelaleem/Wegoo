
namespace Wegoo.Application.Interfaces;


public interface IUnitOfWork : IDisposable
    {
    
	
    //IBookingRepository Booking { get; set; }



    Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
}

