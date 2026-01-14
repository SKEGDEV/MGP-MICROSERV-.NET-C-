using BUCKET_API.CORE.Interfaces;
using Microsoft.AspNetCore.Mvc;
using BUCKET_API.CORE.DTOs.Request;

namespace BUCKET_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BucketController : ControllerBase
    {
        private readonly IBucketService _bucketService;
        public BucketController(IBucketService bucketService)
        {
            _bucketService = bucketService;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromBody] RequestCreateFileDTO request)
        {
            var response = await _bucketService.UploadFileAsync(request);
            return StatusCode(response.statusCode, response);
        }
        [HttpGet("getFile")]
        public async Task<IActionResult> GetFile([FromQuery] string fileName)
        {
            var response = await _bucketService.GetFileAsync(fileName);
            return StatusCode(response.statusCode, response);
        }
        [HttpDelete("delete")]
        public IActionResult DeleteFile([FromQuery] string fileName)
        {
            var response = _bucketService.DeleteFile(fileName);
            return StatusCode(response.statusCode, response);
        }
    }
}
