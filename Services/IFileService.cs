// In Services/IFileService.cs
using Camagru42.DTO;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Camagru42.Services
{
    public interface IFileService
    {
        Task<FileUploadSummary> UploadAsync(Stream fileStream, string contentType);
        void DeleteAsync(string fileName);
    }
}

