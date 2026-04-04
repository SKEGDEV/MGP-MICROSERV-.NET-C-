
using BUCKET_API.CORE.DTOs.Request;
using BUCKET_API.CORE.DTOs.Response;

namespace BUCKET_API.CORE.Interfaces
{
    public interface IBucketService
    {
        Task<ResponseDTO<List<string>>> UploadFilesAsync(RequestCreateFileDTO request);
        Task<ResponseDTO<FileReturnedDTO>> GetFileAsync(string fileName);
        ResponseDTO<bool> DeleteFile(string fileName);
    }
}
