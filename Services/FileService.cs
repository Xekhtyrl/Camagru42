using Microsoft.AspNetCore.WebUtilities;
using Camagru42.DTO;
using Microsoft.Net.Http.Headers;
using System.Drawing;
using Microsoft.IdentityModel.Tokens;
using System.IO;

namespace Camagru42.Services
{
    public class FileService : IFileService
    {
        private readonly List<string> _allowedExtension = [".png", ".jpg", ".jpeg"];

        public void CheckDirectoryPath()
        {
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);
        }

        public async Task<FileUploadSummary> UploadAsync(Stream fileStream, string fileName)
        {
            CheckDirectoryPath();
            var savePath = Path.Combine("wwwroot/uploads/", fileName);
            for (int i = 1; File.Exists(savePath); i++)
            {
                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                var extension = Path.GetExtension(fileName);
                savePath = Path.Combine("wwwroot/uploads/", $"{fileNameWithoutExtension}({i}){extension}");
            }

            if (!validExtension(fileName))
                throw new InvalidDataException("Invalid file format!");

            using (var targetStream = File.Create(savePath))
            {
                await fileStream.CopyToAsync(targetStream);
            }

            return new FileUploadSummary
            {
                FileName = fileName,
                FilePath = savePath.Replace("wwwroot", "")
            };
        }

        public void DeleteAsync(string fileName)
        {
            if (String.IsNullOrEmpty(fileName))
                return;
            var savePath = Path.Combine("wwwroot/", fileName.TrimStart('/'));

            if (File.Exists(savePath))
                File.Delete(savePath);
        }

        private bool validExtension(string fileName)
        {
            var extension = Path.GetExtension(fileName);

            if (!_allowedExtension.Contains(extension))
                return false;
            return true;
        }

        //public async Task<FileUploadSummary> UploadAsync(Stream fileStream, string contentType)
        //{
        //    var fileCount = 0;
        //    long totalSizeInBytes = 0;

        //    var boundary = GetBoundary(MediaTypeHeaderValue.Parse(contentType));

        //    var MultipartReader = new MultipartReader(boundary, fileStream);
        //    var section = await MultipartReader.ReadNextSectionAsync();

        //    var filePaths = new List<string>();
        //    var notUploadedFiles = new List<string>();

        //    while (section != null)
        //    {
        //        var fileSection = section.AsFileSection();

        //        if (fileSection != null)
        //        {
        //            var result = await SaveFileAsync(fileSection, filePaths, notUploadedFiles);

        //            if (result > 0)
        //            {
        //                totalSizeInBytes += result;
        //                fileCount++;
        //            }
        //        }
        //            section = await MultipartReader.ReadNextSectionAsync();
        //    }

        //    return new FileUploadSummary
        //    {
        //        TotalFilesUpload = fileCount,
        //        TotalSizeUpload = ConvertSizeToString(totalSizeInBytes),
        //        FilePath = filePaths,
        //        NotUploadFiles = notUploadedFiles,
        //    };
        //}
    }
}