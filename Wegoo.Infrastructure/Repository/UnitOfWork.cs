namespace Wegoo.Infrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
	private readonly AppDbContext context;


	public IPostRepository Post { get; set; }
	//public IVillaNumberRepository VillaNumber { get; set; }
	//public IAmenityRepository Amenity { get; set; }

 //   public IBookingRepository Booking { get; set; }


    public UnitOfWork(AppDbContext context)
	{
		this.context = context;

    Post = new PostRepository(context);
		//VillaNumber = new VillaNumberRepository(context);
		//Amenity = new AmenityRepository(context);
  //      Booking = new BookingRepository(context);

    }
    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
	{
		return await context.SaveChangesAsync(cancellationToken);
	}

	public void Dispose()
	{
		context.Dispose();
	}


}
