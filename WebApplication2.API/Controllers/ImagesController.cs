using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request)
        {
            validateFile(request);

            if (ModelState.IsValid)
            {

                var ImageDomainModel = new Models.Domain.Image
                {
                    File = request.File,
                    FileExtension = Path.GetExtension(request.File.FileName),
                    FileSizeInByte = request.File.Length,
                    FileName = request.File.FileName,
                    FileDescription = request.FileDescription
                };

                await imageRepository.UploadImage(ImageDomainModel);

                return Ok(ImageDomainModel);

            }
            return BadRequest(ModelState);
        }

        private void validateFile(ImageUploadRequestDto request)
        {
            // Validate file type
            var allowedExtensions = new string[] { ".jpg", ".jpeg", ".png", ".gif" };
            if (!allowedExtensions.Contains(Path.GetExtension(request.File.FileName)))
            {
                ModelState.AddModelError("File", "Unsupported file type. Allowed types are: .jpg, .jpeg, .png, .gif");
            }

            // Validate file size (e.g., max 5MB)
            const long maxFileSize = 5 * 1024 * 1024; // 5MB
            if (request.File.Length > maxFileSize)
            {
                ModelState.AddModelError("File", "File size exceeds the limit of 5MB.");
            }
        }
    }
}
