
namespace BUCKET_API.CORE.DTOs.Other
{
    public class CreateDBFileDTO
    {
        public string keyFilter { get; set; }
        public string fileName { get; set; }
        public string phisicalPath { get; set; }
        public string fileContentType { get; set; }
        public string fileType { get; set; }
        public string system { get; set; }

    }
}
