
using BUCKET_API.CORE.DTOs.Request;

namespace BUCKET_API.CORE.Interfaces
{
    public interface IFilesManagementService
    {
        Task SaveFileAsync(string pathFile, string fileName, string b64Content);
        Task<(byte[], string)> GetFileAsync(string pathFile, string fileName);
        bool DeleteFile(string pathFile);
    }
}
