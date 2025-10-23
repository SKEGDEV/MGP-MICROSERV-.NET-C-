
using BUCKET_API.CORE.DTOs.Request;

namespace BUCKET_API.CORE.Interfaces
{
    public interface IFilesManagementService
    {
        Task<bool> SaveFileAsync(CreateFileDTO request);
        Task<(byte[], string)> GetFileAsync(string pathFile, string fileName);
        bool DeleteFile(string pathFile);
    }
}
