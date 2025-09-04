using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Camagru42.Models
{
    public class CreatePostViewModel
    {
        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }
        public IFormFile? ImgFile { get; set; } // Uploaded file
        public string? CapturedImage { get; set; } // Base64 captured image
    }
}