

using AUTH_API.CORE.DTOs.Other;

namespace AUTH_API.CORE.Interfaces.Infraestructure
{
    public interface ISessionRepository
    {
        Task<ValidJWTDTO> GetSessionBySessionMethod(string sessionMethod);
        Task<Guid> CreateSessionAsync(Guid userUid, Guid clientUid);
        Task RevokeSessionAsync(Guid sessionUid);
        Task<bool> IsSessionActiveAsync(Guid sessionUid);
    }
}
