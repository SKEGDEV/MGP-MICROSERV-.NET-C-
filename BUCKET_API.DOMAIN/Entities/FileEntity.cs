
namespace BUCKET_API.DOMAIN.Entities
{
    public class FileEntity
    {
        public Guid fileGUID { get; set; }
        public string keyFilter { get; set; }
        public string fileName { get; set; }
        public string phisicalPath { get; set; }
        public string fileContentType { get; set; }
        public int fileTypeID { get; set; }
        public int systemID { get; set; }
        public FileType? FileType { get; set; }
        public SystemEntity? System { get; set; }
    }
}
