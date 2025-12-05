using ecomBE.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ecomBE.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;
        private readonly string _baseUrl;
        private readonly ILogger<LocalFileStorageService> _logger;
        private readonly HashSet<string> _allowedExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        public LocalFileStorageService(IConfiguration configuration, ILogger<LocalFileStorageService> logger)
        {
            _logger = logger;
            _uploadPath = configuration["FileStorage:UploadPath"] ?? "wwwroot/uploads";
            _baseUrl = configuration["FileStorage:BaseUrl"] ?? "/uploads";
            
            // Ensure upload directory exists
            Directory.CreateDirectory(_uploadPath);
        }

        public async Task<string> SaveFileAsync(IFormFile file, string directory = "images")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is required", nameof(file));

            if (file.Length > MaxFileSize)
                throw new ArgumentException($"File size exceeds maximum limit of {MaxFileSize / (1024 * 1024)}MB");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                throw new ArgumentException("Invalid file type. Allowed types: jpg, jpeg, png, gif, webp");

            // Create directory path
            var directoryPath = Path.Combine(_uploadPath, directory);
            Directory.CreateDirectory(directoryPath);

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(directoryPath, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation("File saved successfully: {FilePath}", filePath);
                
                // Return the relative path for storing in database
                return Path.Combine(directory, fileName).Replace('\\', '/');
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving file: {FileName}", file.FileName);
                throw new InvalidOperationException("Failed to save file", ex);
            }
        }

        public async Task DeleteFileAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            var fullPath = Path.Combine(_uploadPath, filePath);
            
            try
            {
                if (File.Exists(fullPath))
                {
                    await Task.Run(() => File.Delete(fullPath));
                    _logger.LogInformation("File deleted successfully: {FilePath}", fullPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FilePath}", fullPath);
                throw;
            }
        }

        public async Task<bool> FileExistsAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            var fullPath = Path.Combine(_uploadPath, filePath);
            return await Task.FromResult(File.Exists(fullPath));
        }

        public string GetFileUrl(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return string.Empty;

            return $"{_baseUrl}/{fileName}".Replace('\\', '/');
        }

        public async Task<(byte[] content, string contentType)> GetFileAsync(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("File name is required", nameof(fileName));

            var fullPath = Path.Combine(_uploadPath, fileName);
            
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("File not found", fileName);

            try
            {
                var content = await File.ReadAllBytesAsync(fullPath);
                var extension = Path.GetExtension(fileName).ToLowerInvariant();
                var contentType = GetContentType(extension);
                
                return (content, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading file: {FileName}", fileName);
                throw new InvalidOperationException("Failed to read file", ex);
            }
        }

        private static string GetContentType(string extension)
        {
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }
    }
}