using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Wegoo.Infrastructure.Services;

// IWebHostEnvironment only at this project =====> [wwwrooot]
public class FileService(IWebHostEnvironment webHostEnvironment) : IFileService
{


    #region steps for file uploading
    // 1- check extension
    // 2- check size 
    // 3- get located folder path
    // 4- make attachment name unique 
    // 5- Get File Path
    // 6- Ensure folder exists
    // 7- Delete old file if provided
    // 8- create file stream to copy file(unmanaged)
    // 9- use stream to copy file
	//10- return file name		
    #endregion

    List<string> allowedImageFormats = new List<string>{ ".jpg",  ".jpeg", ".png",".avif",".heic"};
	const int _maxSize = 3_145_728; // 3mb
    public async Task<string> UploadImageAsync(IFormFile image, string savedFolderName,
					string? oldFileName = null, CancellationToken cancellationToken = default)
	{

        // 1- check extension
		var extension = Path.GetExtension(image.FileName);
		if (!allowedImageFormats.Contains(extension)) return string.Empty;

        
		// 2- check size 
		if(image.Length == 0 || image.Length > _maxSize) return string.Empty;


        // 3- get located folder path
        var uploadedPath = Path.Combine(webHostEnvironment.WebRootPath, "Uploads", savedFolderName);


        // 4- make attachment name unique 
        var fileName = Guid.CreateVersion7().ToString() + Path.GetExtension(image.FileName);

        // 5- Get File Path
        var path = Path.Combine(uploadedPath, fileName);


        // 6- Ensure folder exists
        if (!Directory.Exists(uploadedPath))
            Directory.CreateDirectory(uploadedPath);


        // 7- Delete old file if provided
    if (!string.IsNullOrEmpty(oldFileName) && oldFileName.ToLower()!= "profile.jpg".ToLower())
		{
			var oldFilePath = Path.Combine(uploadedPath, oldFileName);
			if (File.Exists(oldFilePath))
				File.Delete(oldFilePath);
		}

        // 8- create file stream to copy file(unmanaged)
        await using var stream = File.Create(path);

        // 9- use stream to copy file
        await image.CopyToAsync(stream, cancellationToken);

        //10- return file name		    
        return fileName;

    }

    public async Task<List<string>> UploadImagesAsync(
				List<IFormFile> images, string savedFolderName,
				CancellationToken cancellationToken = default)
	{

		var uploadedFileNames = new List<string>();

		foreach (var image in images)
		{
			if (image == null || image.Length == 0)
				continue;

			uploadedFileNames.Add(await UploadImageAsync(image, savedFolderName, cancellationToken: cancellationToken));
		}

		return uploadedFileNames;
	}

	// delete image from server and the full record will remove from db which holds the the item info + image name
	public bool DeleteImage(string savedFolderName, string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
			return false;

		var filePath = Path.Combine(webHostEnvironment.WebRootPath, "Uploads", savedFolderName, fileName);

		if (!File.Exists(filePath))
			return false;

		File.Delete(filePath);
		return true;
	}
}
