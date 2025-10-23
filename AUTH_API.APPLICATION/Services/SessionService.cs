
using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.DTOs.Request;
using AUTH_API.CORE.Interfaces.Infraestructure;

namespace AUTH_API.APPLICATION.Services
{
    public class SessionService
    {
        private readonly IUserRepository _userRepository;
        public SessionService(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }
        public async Task CreateNewUser(SignupRequestDTO request)
        {
            bool userNameExist = await _userRepository.UserExistAsync(request.userSessionName);
            bool emailExist = await _userRepository.UserExistAsync(request.email);
            if(userNameExist)
            {

            }
            if(emailExist)
            {

            }
            await _userRepository.CreateNewUserAsync(request);
            AccountSigningDTO signingDTO = await _userRepository.GetUserSigningASync(request.userSessionName);
        }
    }
}
