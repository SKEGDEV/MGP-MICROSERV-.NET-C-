using BUCKET_API.CORE.DTOs.Other;

namespace BUCKET_API.CORE.Interfaces
{
    public interface IFileRepository
    {
        Task SaveFilesAsync(List<CreateDBFileDTO> files);
    }
}
