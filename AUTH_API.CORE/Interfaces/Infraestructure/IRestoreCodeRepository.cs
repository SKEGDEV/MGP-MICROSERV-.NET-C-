
using AUTH_API.CORE.DTOs.Other;

namespace AUTH_API.CORE.Interfaces.Infraestructure
{
    public interface IRestoreCodeRepository
    {
        Task CreateRestoreCodeAsync(NewRestoreCodeDTO request);
        Task<RestoreCodeToValidate> GetRestoreCodeToValidateAsync(string code, string sessionMethod);
        Task MarkCodeAsUsedAsync(string code, string sessionMethod);
    }
}
