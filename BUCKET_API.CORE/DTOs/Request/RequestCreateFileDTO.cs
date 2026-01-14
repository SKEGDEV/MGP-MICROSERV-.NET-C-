
namespace BUCKET_API.CORE.DTOs.Request
{
    public class RequestCreateFileDTO
    {
        public string keyFilter { get; set; }
        public string fileSystem { get; set; }
        public List<CreateFileDTO> files { get; set; }
    }
}
