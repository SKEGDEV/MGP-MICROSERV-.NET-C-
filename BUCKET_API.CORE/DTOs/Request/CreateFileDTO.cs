
namespace BUCKET_API.CORE.DTOs.Request
{
    public class CreateFileDTO
    {
        public string fileType { get; set; }
        public string fileBase64 { get; set; }
        public string fileExtension { get; set; }
    }
}
