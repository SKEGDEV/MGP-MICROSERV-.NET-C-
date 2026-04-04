using AUTH_API.CORE.Interfaces.Infraestructure;
using AUTH_API.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace AUTH_API.INFRAESTRUCTURE.Repositories
{
    public class ClientSSORepository : IClientSSORepository
    {
        private readonly DBContext _context;
        public ClientSSORepository(DBContext context)
        {
            _context = context;
        }

        public async Task<string> GetSecretKeyClientAsync(string clientCode)
        {
            return await _context.ClientSSO
                .Where(c => c.clientCode == clientCode)
                .Select(c => c.clientSecret)
                .FirstOrDefaultAsync();
        }

    }
}
