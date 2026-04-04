
namespace BUCKET_API.CORE.Interfaces
{
    public interface IHelper
    {
        string GetFilePath(string fileName);
        string GetTraceId();
        public string buildFileName(string fileSystem, string fileExtension, string fileType);
        string GetMimeType(string fileName);
    }
}
