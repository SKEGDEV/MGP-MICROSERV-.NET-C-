using Microsoft.EntityFrameworkCore;
using AUTH_API.INFRAESTRUCTURE.Context;

namespace AUTH_API.INFRAESTRUCTURE.Repositories
{
    public class SessionRepository
    {
        private readonly DBContext _context;
        public SessionRepository(DBContext context)
        {
            _context = context;
        }

        #region public
        
        #endregion

        #region private

        #endregion
    }
}
