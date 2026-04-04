
using BUCKET_API.CORE.Interfaces;

namespace BUCKET_API.APPLICATION.Helpers
{
    public class FilesHelper : IHelper
    {
        private readonly ISetttings _settings;
        public FilesHelper(ISetttings settings)
        {
            _settings = settings;
        }
        public string buildFileName(string fileSystem, string fileExtension, string fileType)
        {
            return $"{fileType}_{fileSystem}_{DateTime.UtcNow.ToString("yyyyMMddHHmmss")}.{fileExtension}";
        }
        public string GetFilePath(string fileName)
        {
            string lower = fileName.ToLower();
            string? path = lower switch
            {
                string f when f.StartsWith("usr_") => _settings.PATH_USRIMG,
                string f when f.StartsWith("sys_") => _settings.PATH_SYSIMG,
                string f when f.StartsWith("hospital_") => _settings.PATH_HOSPITALIMG,
                string f when f.StartsWith("product_") => _settings.PATH_PRODUCTIMG,
                _ => null
            };
            return path is not null ? path : _settings.PATH_DEFAULTIMG;
        }

        public string GetTraceId()
        {
            string uid = Guid.NewGuid().ToString("N");
            string fecha = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            return $"{_settings.APP_ID}_{uid}_{fecha}";
        }
        public string GetMimeType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };
        }
    }
}
