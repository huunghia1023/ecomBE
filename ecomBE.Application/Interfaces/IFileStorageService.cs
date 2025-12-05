using Microsoft.AspNetCore.Http;

namespace ecomBE.Core.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string directory = "images");
        Task DeleteFileAsync(string filePath);
        Task<bool> FileExistsAsync(string filePath);
        string GetFileUrl(string fileName);
        Task<(byte[] content, string contentType)> GetFileAsync(string fileName);
    }
}