using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.DTOs.Request;
using AUTH_API.CORE.Interfaces.Infraestructure;
using AUTH_API.DOMAIN.Entities;
using AUTH_API.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace AUTH_API.INFRAESTRUCTURE.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DBContext _context;
        private readonly ICrypto _crypto;
        public UserRepository(DBContext context, ICrypto crypto) 
        { 
            _context = context;
            _crypto = crypto;
        }
        #region PublicMethods
        public async Task CreateNewUserAsync(SignupRequestDTO request)
        {
            User newUser = new User
            {
                userUID = Guid.NewGuid(),
                email = request.email,
                userSessionName = request.userSessionName,
                userFullName = request.userFullName,
                userPassword = _crypto.HashPassword(request.userPassword),
                userStatusId = 1,
                userCreatedAt = DateTime.Now,
                userLastLogin = null
            };
            _context.User.Add(newUser);
            await _context.SaveChangesAsync();
        }
        public async Task<AccountSigningDTO> GetUserSigningASync(string signingMethod)
        {
            return await _context.User
                   .Where(u => u.email == signingMethod || u.userSessionName == signingMethod)
                   .Select(u => new AccountSigningDTO
                   {
                       userUID = u.userUID,
                       userFullName = u.userFullName,
                       userPassword = u.userPassword,
                       userStatusId = u.userStatusId,
                       userStatusName = u.UserStatus.userStatusName,
                       userStatusDescription = u.UserStatus.userStatusDescription
                   }).FirstOrDefaultAsync();
        }
        public async Task UpdateUserInformationAsync(RequestUpdateUserDTO request)
        {
            User userUpdated = await GetUserBySessionMethodAsync(request.userSessionMethod);
            userUpdated.email = request.email;
            userUpdated.userFullName = request.userFullName;
            userUpdated.userStatusId = request.userStatusId;
            _context.User.Update(userUpdated);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateTraceIdUserAsync(string traceId, string sessionMethod)
        {
            User userWithNewTraceId = await GetUserBySessionMethodAsync(sessionMethod);
            userWithNewTraceId.userTraceId = traceId;
            _context.User.Update(userWithNewTraceId);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateUserPasswordAsync(string newPassword, string sessionMethod)
        {
            User userWithNewPassword = await GetUserBySessionMethodAsync(sessionMethod);
            userWithNewPassword.userPassword = _crypto.HashPassword(newPassword);
            _context.User.Update(userWithNewPassword);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> UserExistAsync(string sessionMethod)
        {
            int count = await _context.User
                        .CountAsync(u => (u.email == sessionMethod || u.userSessionName == sessionMethod) && u.userStatusId == 1);
            return count > 0;
        }
        #endregion
        #region PrivateMethods
        private async Task<User> GetUserBySessionMethodAsync(string sessionMethod)
        {
            return await _context.User
                   .Where(u => u.email == sessionMethod || u.userSessionName == sessionMethod)
                   .FirstOrDefaultAsync();
        }
        #endregion
    }
}
