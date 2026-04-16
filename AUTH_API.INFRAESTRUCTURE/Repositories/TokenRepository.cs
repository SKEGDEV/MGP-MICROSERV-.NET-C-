using AUTH_API.CORE.Interfaces.Infraestructure;
using AUTH_API.DOMAIN.Entities;
using AUTH_API.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace AUTH_API.INFRAESTRUCTURE.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly DBContext _context;
        public TokenRepository(DBContext context)
        {
            _context = context;
        }

        public async Task AddTokenAsync(Token token)
        {
            _context.Token.Add(token);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTokenAsync(Token token)
        {
            _context.Token.Update(token);
            await _context.SaveChangesAsync();
        }

        public async Task<Token?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Token
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.refreshToken == refreshToken);
        }

        public async Task RevokeTokensForUserAsync(string userUid)
        {
            var activeTokens = await _context.Token
                .Where(t => t.userUID == userUid)
                .ToListAsync();

            if (activeTokens.Any())
            {
                _context.Token.RemoveRange(activeTokens);
                await _context.SaveChangesAsync();
            }
        }
    }
}
