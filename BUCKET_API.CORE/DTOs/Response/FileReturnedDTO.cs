
namespace BUCKET_API.CORE.DTOs.Response
{
    public class FileReturnedDTO
    {
        public string fileName { get; set; }
        public string fileContentType { get; set; }
        public string filebase64 { get; set; }
    }
}
