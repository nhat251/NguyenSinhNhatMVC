using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace NguyenSinhNhatMVC.Helpers
{
    public class CloudinaryHelper
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryHelper(IConfiguration configuration)
        {
            var cloudName = configuration["Cloudinary:CloudName"];
            var apiKey = configuration["Cloudinary:ApiKey"];
            var apiSecret = configuration["Cloudinary:ApiSecret"];

            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account);
        }

        public async Task<string?> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            try
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    UniqueFilename = true,           
                    Overwrite = false,                 
                    Transformation = new Transformation()
                        .Width(800)
                        .Height(600)
                        .Crop("limit")                 
                        .Quality("auto")              
                        .FetchFormat("auto"),
                    Folder = "FU/images",
                };
                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                Console.WriteLine($"Cloudinary upload result: {uploadResult?.SecureUrl}"); // Log URL d? debug
                // FIX: check null tru?c khi .ToString()
                if (uploadResult == null || uploadResult.SecureUrl == null)
                {
                    // Log l?i ra console d? debug
                    Console.WriteLine($"Cloudinary upload failed: {uploadResult?.Error?.Message ?? "Unknown error"}");
                    return null;
                }

                return uploadResult.SecureUrl.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cloudinary exception: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteImageAsync(string publicId)
        {
            try
            {
                var deleteParams = new DeletionParams(publicId);
                var result = await _cloudinary.DestroyAsync(deleteParams);
                return result.Result == "ok";
            }
            catch
            {
                return false;
            }
        }
    }
}