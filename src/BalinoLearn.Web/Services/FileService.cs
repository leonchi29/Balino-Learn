namespace BalinoLearn.Web.Services;

/// <summary>
/// Handles file uploads for videos, images and documents
/// </summary>
public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<FileService> _logger;

    public FileService(IWebHostEnvironment env, ILogger<FileService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<string> UploadVideoAsync(Stream fileStream, string fileName)
    {
        return await SaveFileAsync(fileStream, fileName, "videos");
    }

    public async Task<string> UploadImageAsync(Stream fileStream, string fileName)
    {
        return await SaveFileAsync(fileStream, fileName, "images");
    }

    public async Task<string> UploadDocumentAsync(Stream fileStream, string fileName)
    {
        return await SaveFileAsync(fileStream, fileName, "documents");
    }

    public Task DeleteFileAsync(string filePath)
    {
        var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Deleted file: {FilePath}", filePath);
        }
        return Task.CompletedTask;
    }

    private async Task<string> SaveFileAsync(Stream fileStream, string fileName, string folder)
    {
        // Sanitize filename
        var safeFileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
        var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", folder);

        Directory.CreateDirectory(uploadsPath);

        var filePath = Path.Combine(uploadsPath, safeFileName);

        using var outputStream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(outputStream);

        _logger.LogInformation("Uploaded file: {FileName} to {Folder}", fileName, folder);

        return $"/uploads/{folder}/{safeFileName}";
    }
}
