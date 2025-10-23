using BUCKET_API.CORE.Interfaces;

namespace BUCKET_API
{
    public class Settings : ISetttings
    {
        public string PATH_USRIMG { get; set; } = "";
        public string PATH_SYSIMG { get; set; } = "";
        public string PATH_HOSPITALIMG { get; set; } = "";
        public string PATH_PRODUCTIMG { get; set; } = "";
        public string PATH_DEFAULTIMG { get; set; } = "";
        public string APP_ID { get; set; } = "";
    }
}
