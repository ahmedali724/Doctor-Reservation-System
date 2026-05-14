using Microsoft.AspNetCore.Http;

namespace Doctor_Reservation_System.Services
{
    /// <summary>
    /// Service for handling image uploads with validation and file management
    /// </summary>
    public interface IImageUploadService
    {
        Task<(bool Success, string? FilePath, string? ErrorMessage)> UploadImageAsync(
            IFormFile file, 
            string folderName, 
            string? existingFilePath = null);
        
        bool DeleteImage(string filePath);
        bool ValidateImage(IFormFile file, out string? errorMessage);
    }

    public class ImageUploadService : IImageUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };

        public ImageUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Validates image file size and extension
        /// </summary>
        public bool ValidateImage(IFormFile file, out string? errorMessage)
        {
            errorMessage = null;

            if (file == null || file.Length == 0)
            {
                errorMessage = "No file selected.";
                return false;
            }

            // Check file size
            if (file.Length > _maxFileSize)
            {
                errorMessage = $"Image file size cannot exceed {_maxFileSize / (1024 * 1024)}MB.";
                return false;
            }

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
            {
                errorMessage = $"Only image files ({string.Join(", ", _allowedExtensions)}) are allowed.";
                return false;
            }

            // Check if it's actually an image by reading the header
            try
            {
                using var stream = file.OpenReadStream();
                var buffer = new byte[8];
                stream.Read(buffer, 0, 8);

                // Check for common image file signatures
                bool isImage = IsValidImageHeader(buffer, extension);
                if (!isImage)
                {
                    errorMessage = "The uploaded file is not a valid image.";
                    return false;
                }
            }
            catch
            {
                errorMessage = "Unable to validate the image file.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Uploads an image file and optionally deletes the existing one
        /// </summary>
        public async Task<(bool Success, string? FilePath, string? ErrorMessage)> UploadImageAsync(
            IFormFile file,
            string folderName,
            string? existingFilePath = null)
        {
            // Validate the image
            if (!ValidateImage(file, out var validationError))
            {
                return (false, null, validationError);
            }

            try
            {
                // Create upload directory if it doesn't exist
                var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", folderName);
                Directory.CreateDirectory(uploadFolder);

                // Generate unique filename
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, uniqueFileName);

                // Save the file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Delete old file if exists
                if (!string.IsNullOrEmpty(existingFilePath))
                {
                    DeleteImage(existingFilePath);
                }

                // Return web path
                var webPath = $"/uploads/{folderName}/{uniqueFileName}";
                return (true, webPath, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"Error uploading image: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes an image file from the server
        /// </summary>
        public bool DeleteImage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            try
            {
                var physicalPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                    return true;
                }
            }
            catch
            {
                // Log error if needed
            }

            return false;
        }

        /// <summary>
        /// Validates image file header (magic numbers)
        /// </summary>
        private bool IsValidImageHeader(byte[] buffer, string extension)
        {
            // JPEG: FF D8 FF
            if (extension == ".jpg" || extension == ".jpeg")
            {
                return buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF;
            }

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (extension == ".png")
            {
                return buffer[0] == 0x89 && buffer[1] == 0x50 && 
                       buffer[2] == 0x4E && buffer[3] == 0x47;
            }

            // GIF: 47 49 46 38
            if (extension == ".gif")
            {
                return buffer[0] == 0x47 && buffer[1] == 0x49 && 
                       buffer[2] == 0x46 && buffer[3] == 0x38;
            }

            return false;
        }
    }
}
