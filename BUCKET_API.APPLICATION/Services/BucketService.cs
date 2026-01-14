using BUCKET_API.CORE.Dictionaries;
using BUCKET_API.CORE.DTOs.Request;
using BUCKET_API.CORE.DTOs.Response;
using BUCKET_API.CORE.Interfaces;

namespace BUCKET_API.APPLICATION.Services
{
    public class BucketService : IBucketService
    {
        private readonly IFilesManagementService _filesManagementService;
        private readonly IHelper _helper;
        private readonly SuccessDictionary _successDictionary;
        public BucketService(IFilesManagementService filesManagementService, IHelper helper, SuccessDictionary successDictionary)
        {
            _filesManagementService = filesManagementService;
            _helper = helper;
            _successDictionary = successDictionary;
        }
        public async Task<ResponseDTO<bool>> UploadFilesMassiveAsync(RequestCreateFileDTO request)
        {
            try
            {
                if(request.files.Count == 1)
                {

                }
                int concurrency = 2;
                string fileName = string.Empty;
                string filePath = string.Empty;
                using var semaphore = new SemaphoreSlim(concurrency);
                var tasks = request.files.Select(async (file, index) =>
                {
                    try
                    {
                        fileName = _helper.buildFileName($"{request.fileSystem}_I{index}", file.fileExtension, file.fileType);
                        filePath = _helper.GetFilePath(fileName);
                        await _filesManagementService.SaveFileAsync(filePath, fileName, file.fileBase64);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });
                await Task.WhenAll(tasks);
                return new ResponseDTO<bool>
                {
                    success = true,
                    statusCode = 200,
                    message = _successDictionary.GetMessage(_successDictionary.SFL001),
                    data = true,
                    traceId = _helper.GetTraceId()
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseDTO<FileReturnedDTO>> GetFileAsync(string fileName)
        {
            try
            {
                string pathFile = _helper.GetFilePath(fileName);
                var (fileContent, contentType) = await _filesManagementService.GetFileAsync(pathFile, fileName);
                return new ResponseDTO<FileReturnedDTO>
                {
                    success = true,
                    statusCode = 200,
                    message = _successDictionary.GetMessage(_successDictionary.SFL002),
                    data = new FileReturnedDTO
                    {
                        filebase64 = Convert.ToBase64String(fileContent),
                        fileContentType = contentType
                    },
                    traceId = _helper.GetTraceId()
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public ResponseDTO<bool> DeleteFile(string fileName)
        {
            try
            {
                string pathFile = _helper.GetFilePath(fileName);
                bool result = _filesManagementService.DeleteFile($"{pathFile}/{fileName}");
                return new ResponseDTO<bool>
                {
                    success = true,
                    statusCode = 200,
                    message = _successDictionary.GetMessage(_successDictionary.SFL003),
                    data = result,
                    traceId = _helper.GetTraceId()
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
