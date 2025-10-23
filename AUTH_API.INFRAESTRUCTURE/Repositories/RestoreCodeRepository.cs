using AUTH_API.CORE.DTOs.Other;
using AUTH_API.DOMAIN.Entities;
using AUTH_API.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace AUTH_API.INFRAESTRUCTURE.Repositories
{
    public class RestoreCodeRepository
    {
        private readonly DBContext _context;
        public RestoreCodeRepository(DBContext context) 
        {
            _context = context;
        }
        #region PublicMethods
        public async Task CreateRestoreCodeAsync(NewRestoreCodeDTO request)
        {
            RestoreCode newRestoreCode = new RestoreCode
            {
                restoreUID = Guid.NewGuid(),
                userUID = request.userUID,
                code = request.code,
                expiration = request.expiration,
                isUsed = false
            };
            _context.RestoreCode.Add(newRestoreCode);
            await _context.SaveChangesAsync();
        }
        public async Task<RestoreCodeToValidate> GetRestoreCodeToValidateAsync(string code, string sessionMethod)
        {
            return await _context.RestoreCode
                   .Where(r => r.code == code && (r.User.email == sessionMethod || r.User.userSessionName == sessionMethod))
                   .Select(r => new RestoreCodeToValidate
                   {
                       isUsed = r.isUsed,
                       expiration = r.expiration
                   }).FirstOrDefaultAsync();
        }
        public async Task MarkCodeAsUsedAsync(string code, string sessionMethod)
        {
            RestoreCode codeToMark = await GetUserBySessionMethodAsync(code, sessionMethod);
            codeToMark.isUsed = true;
            _context.RestoreCode.Update(codeToMark);
            await _context.SaveChangesAsync();
        }
        #endregion
        #region PrivateMethods
        private async Task<RestoreCode> GetUserBySessionMethodAsync(string code, string sessionMethod)
        {
            return await _context.RestoreCode
                   .Where(r => r.code == code && (r.User.email == sessionMethod || r.User.userSessionName == sessionMethod))
                   .FirstOrDefaultAsync();
        }
        #endregion
    }
}
