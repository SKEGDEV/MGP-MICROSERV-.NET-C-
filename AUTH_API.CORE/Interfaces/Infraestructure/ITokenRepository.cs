using AUTH_API.DOMAIN.Entities;

namespace AUTH_API.CORE.Interfaces.Infraestructure
{
    public interface ITokenRepository
    {
        Task AddTokenAsync(Token token);
        Task UpdateTokenAsync(Token token);
        Task<Token?> GetByRefreshTokenAsync(string refreshToken);
        Task RevokeTokensForUserAsync(string userUid);
    }
}
