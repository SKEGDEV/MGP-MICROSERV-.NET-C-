using BUCKET_API.CORE.Dictionaries;
using BUCKET_API.CORE.DTOs.Request;
using BUCKET_API.CORE.Interfaces;
using System.Text.RegularExpressions;

namespace BUCKET_API.INFRASTRUCTURE.FilesManagement
{
    public class FilesManagementService : IFilesManagementService
    {
        private readonly ErrorDictionary _errors;
        public FilesManagementService(ErrorDictionary errors)
        {
            _errors = errors;
        }
        public async Task<bool> SaveFileAsync(CreateFileDTO request)
        {
            try
            {

                if(!Directory.Exists(request.pathFile))
                {
                    Directory.CreateDirectory(request.pathFile);
                }   
                string b64img = Regex.Replace(request.Base64Content, @"^data:image\/[a-zA-Z-]+;base64,", string.Empty);
                byte[] fileBytes = Convert.FromBase64String(b64img);
                await File.WriteAllBytesAsync($"{request.pathFile}/{request.FileName}", fileBytes);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<(byte[], string)> GetFileAsync(string pathFile, string fileName)
        {
            try
            {
                string fullPath = $"{pathFile}/{fileName}";
                if (!File.Exists(fullPath))
                {
                    throw new Exception(_errors.GetError(_errors.FL002));
                }
                byte[] fileBytes = await File.ReadAllBytesAsync(fullPath);
                return (fileBytes, GetMimeType(fileName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool DeleteFile(string pathFile)
        {
            try
            {
                if (!File.Exists(pathFile))
                {
                    throw new Exception(_errors.GetError(_errors.FL002));
                }
                File.Delete(pathFile);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string GetMimeType(string fileName)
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
