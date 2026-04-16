using AUTH_API.CORE.DTOs.Response;
using AUTH_API.DOMAIN.Entities;

namespace AUTH_API.CORE.Interfaces.Application
{
    public interface ITokenService
    {
        Task<TokenResponseDTO> GenerateTokensAsync(User user, Guid sessionUid);
        string GenerateRefreshToken();
    }
}
