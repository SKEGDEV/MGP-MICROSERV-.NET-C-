using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.Interfaces.Infraestructure;
using AUTH_API.DOMAIN.Entities;
using AUTH_API.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace AUTH_API.INFRAESTRUCTURE.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly DBContext _context;
        public SessionRepository(DBContext context)
        {
            _context = context;
        }

        #region public

        public async Task<ValidJWTDTO> GetSessionBySessionMethod(string sessionMethod)
        {
            return await _context.Session
                .Where(s => s.User.email == sessionMethod || s.User.userSessionName == sessionMethod)
                .Select(s => new ValidJWTDTO
                {
                    traceId = s.User.userTraceId,
                    sessionId = s.sessionTraceUID
                }).FirstOrDefaultAsync();
        }
        
        public async Task<Guid> CreateSessionAsync(Guid userUid, Guid clientUid)
        {
            var session = new Session
            {
                sessionUID = Guid.NewGuid(),
                userUID = userUid,
                clientUID = clientUid,
                sessionTraceUID = Guid.NewGuid(),
                isActive = true
            };
            _context.Session.Add(session);
            await _context.SaveChangesAsync();
            return session.sessionTraceUID;
        }

        public async Task RevokeSessionAsync(Guid sessionUid)
        {
            var session = await _context.Session.FirstOrDefaultAsync(s => s.sessionTraceUID == sessionUid);
            if (session != null)
            {
                session.isActive = false;
                _context.Session.Update(session);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsSessionActiveAsync(Guid sessionUid)
        {
            return await _context.Session.AnyAsync(s => s.sessionTraceUID == sessionUid && s.isActive);
        }

        #endregion
    }
}
