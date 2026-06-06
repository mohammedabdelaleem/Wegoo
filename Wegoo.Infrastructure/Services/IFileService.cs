
using Microsoft.AspNetCore.Http;

namespace Wegoo.Infrastructure.Services;

public interface IFileService
{
	Task<string> UploadImageAsync(IFormFile image, string savedFolderName, string? oldFileName = null, CancellationToken cancellationToken = default);

	Task<List<string>> UploadImagesAsync(List<IFormFile> images, string savedFolderName, CancellationToken cancellationToken = default);
	bool DeleteImage(string savedFolderName, string fileName);
}
