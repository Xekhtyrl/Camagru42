using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Camagru42.Utilities;
using Camagru42.Services;


namespace Camagru42.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;

        public FileController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpPost("upload-stream-multipartreader")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [MultipartFormData]
        [DisableFormValueModelBinding]
        public async Task<IActionResult> Upload()
        {
            var fileUploadSummary = await _fileService.UploadAsync(Request.BodyReader.AsStream(), Request.ContentType!);
            
            return CreatedAtAction(nameof(Upload), fileUploadSummary);
        }
    }
}
