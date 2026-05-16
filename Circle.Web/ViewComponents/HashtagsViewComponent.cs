using Wegoo.Application.Interfaces;

namespace Wegoo.Web.ViewComponents;

public class HashtagsViewComponent(IUnitOfWork unitOfWork) : ViewComponent // mini controller which include logic
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken=default)
    {
        var hashtags = await _unitOfWork.Hashtag.GetAllAsync(
            x=>x.CreatedDate >= DateTime.UtcNow.AddDays(-70), // i need to make this last 7 days
            orderByExpression: x=>x.Count,
            order:SharedData.OrderBy.Descending,
            cancellationToken:cancellationToken);

        return View(hashtags);
    }
}
