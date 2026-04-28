using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace ECommerce1.Services
{
    public interface IFileService
    {
        Task<string> UploadImageAsync(IFormFile file, bool useCloud = false);
    }

    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public FileService(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
            _httpClient = new HttpClient();
        }

        public async Task<string> UploadImageAsync(IFormFile file, bool useCloud = false)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File không hợp lệ.");

            if (useCloud)
            {
                return await UploadToCloudAsync(file);
            }
            else
            {
                return await UploadToLocalAsync(file);
            }
        }

        private async Task<string> UploadToLocalAsync(IFormFile file)
        {
            string uploadFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            string fileExtension = Path.GetExtension(file.FileName);
            string uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
            string filePath = Path.Combine(uploadFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/uploads/{uniqueFileName}";
        }

        private async Task<string> UploadToCloudAsync(IFormFile file)
        {
            var cloudName = _config["CloudUpload:CloudName"];
            var apiKey = _config["CloudUpload:ApiKey"];
            var apiSecret = _config["CloudUpload:ApiSecret"];

            if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
                throw new Exception("Chưa cấu hình Cloudinary (CloudName, ApiKey, ApiSecret) trong appsettings.json.");

            Account account = new Account(cloudName, apiKey, apiSecret);
            Cloudinary cloudinary = new Cloudinary(account);

            using (var stream = file.OpenReadStream())
            {
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "ecommerce_uploads" // Bạn có thể đổi tên thư mục theo ý muốn
                };

                var uploadResult = await cloudinary.UploadAsync(uploadParams);

                if (uploadResult.Error != null)
                {
                    throw new Exception($"Lỗi khi upload lên Cloudinary: {uploadResult.Error.Message}");
                }

                return uploadResult.SecureUrl.ToString();
            }
        }
    }
}
