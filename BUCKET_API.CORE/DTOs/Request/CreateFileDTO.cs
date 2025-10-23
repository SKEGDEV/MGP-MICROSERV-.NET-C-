
namespace BUCKET_API.CORE.DTOs.Request
{
    public class CreateFileDTO
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string Base64Content { get; set; }
        public string? pathFile { get; set; }
    }
}
