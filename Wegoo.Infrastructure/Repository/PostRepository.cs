using Microsoft.AspNetCore.Mvc;
using Stripe;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.Entities.NessessaryVM;
using Wegoo.Infrastructure.Services;
using Wegoo.Utilities.Extensions;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Infrastructure.Repository;

public class PostRepository(
  AppDbContext context
       )
    : GenericRepository<Post>(context), IPostRepository
{
    private readonly AppDbContext _context = context;


    // custome for this service 

    public async Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken)
    {
        var item = await GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

        return (item != null && !string.IsNullOrEmpty(item.ImgName)) ?
                     item.ImgName : "x.png";

    }
}
