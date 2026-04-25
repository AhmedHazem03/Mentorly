using Microsoft.AspNetCore.Http;

namespace G_P2026.Services.Interfaces
{
    public interface ICloudinaryService
    {
        /// <summary>Uploads an image to Cloudinary and returns the secure URL.</summary>
        Task<string> UploadImageAsync(IFormFile file, string folder);

        /// <summary>Deletes an image from Cloudinary by its public ID.</summary>
        Task<bool> DeleteImageAsync(string publicId);
    }
}
