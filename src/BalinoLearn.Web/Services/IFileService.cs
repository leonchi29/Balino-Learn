namespace BalinoLearn.Web.Services;

public interface IFileService
{
    Task<string> UploadVideoAsync(Stream fileStream, string fileName);
    Task<string> UploadImageAsync(Stream fileStream, string fileName);
    Task<string> UploadDocumentAsync(Stream fileStream, string fileName);
    Task DeleteFileAsync(string filePath);
}
