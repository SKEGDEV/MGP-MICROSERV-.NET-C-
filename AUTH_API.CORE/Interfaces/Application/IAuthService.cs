using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.DTOs.Request;
using AUTH_API.CORE.DTOs.Response;

namespace AUTH_API.CORE.Interfaces.Application
{
    public interface IAuthService
    {
        Task CreateAccountAsync(SignupRequestDTO request);
        Task<TokenResponseDTO> LoginAsync(SigningRequestDTO request);
        Task<TokenResponseDTO> RefreshTokenAsync(RefreshTokenRequestDTO request);
        Task LogoutAsync(Guid sessionUid);
        Task<ValidJWTDTO> ValidateSessionAsync(string token);
    }
}
