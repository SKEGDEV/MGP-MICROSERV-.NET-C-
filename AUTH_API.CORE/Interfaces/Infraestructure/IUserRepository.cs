
using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.DTOs.Request;

namespace AUTH_API.CORE.Interfaces.Infraestructure
{
    public interface IUserRepository
    {
        Task CreateNewUserAsync(SignupRequestDTO request);
        Task<AccountSigningDTO> GetUserSigningASync(string signingMethod);
        Task UpdateUserInformationAsync(RequestUpdateUserDTO request);
        Task UpdateTraceIdUserAsync(string traceId, string sessionMethod);
        Task UpdateUserPasswordAsync(string newPassword, string sessionMethod);
        Task<bool> UserExistAsync(string sessionMethod);
    }
}
