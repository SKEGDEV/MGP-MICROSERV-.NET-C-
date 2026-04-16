using AUTH_API.CORE.Dictionaries;
using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.DTOs.Request;
using AUTH_API.CORE.DTOs.Response;
using AUTH_API.CORE.Exceptions;
using AUTH_API.CORE.Interfaces.Application;
using AUTH_API.CORE.Interfaces.Infraestructure;
using AUTH_API.DOMAIN.Entities;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;

namespace AUTH_API.APPLICATION.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITokenRepository _tokenRepository;
        private readonly ITokenService _tokenService;
        private readonly ICrypto _crypto;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUserRepository userRepository,
            ISessionRepository sessionRepository,
            ITokenRepository tokenRepository,
            ITokenService tokenService,
            ICrypto crypto,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _sessionRepository = sessionRepository;
            _tokenRepository = tokenRepository;
            _tokenService = tokenService;
            _crypto = crypto;
            _configuration = configuration;
        }

        public async Task CreateAccountAsync(SignupRequestDTO request)
        {
            if (await _userRepository.UserExistAsync(request.email))
            {
                throw new AppException(AuthDictionary.AUTH005, "User already exists.", 409);
            }
            
            await _userRepository.CreateNewUserAsync(request);
        }

        public async Task<TokenResponseDTO> LoginAsync(SigningRequestDTO request)
        {
            var user = await _userRepository.GetUserSigningASync(request.email ?? request.sessionName);
            if (user == null || !_crypto.VerifyPassword(request.password, user.userPassword))
            {
                throw new AppException(AuthDictionary.AUTH001, "Invalid credentials.", 401);
            }

            if (user.userStatusId != 1)
            {
                throw new AppException(AuthDictionary.AUTH002, "Account disabled.", 403);
            }

            await _tokenRepository.RevokeTokensForUserAsync(user.userUID.ToString());

            Guid clientUid = Guid.Empty;
            var sessionUid = await _sessionRepository.CreateSessionAsync(user.userUID, clientUid);

            var fullUser = new User { userUID = user.userUID, email = user.email };
            var tokens = await _tokenService.GenerateTokensAsync(fullUser, sessionUid);

            var expirationDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");

            await _tokenRepository.AddTokenAsync(new Token
            {
                tokenUID = Guid.NewGuid(),
                userUID = user.userUID.ToString(),
                accessToken = tokens.accessToken,
                refreshToken = tokens.refreshToken,
                expiration = DateTime.UtcNow.AddDays(expirationDays)
            });

            return tokens;
        }

        public async Task<TokenResponseDTO> RefreshTokenAsync(RefreshTokenRequestDTO request)
        {
            var storedToken = await _tokenRepository.GetByRefreshTokenAsync(request.refreshToken);
            if (storedToken == null || storedToken.expiration < DateTime.UtcNow)
            {
                throw new AppException(AuthDictionary.AUTH003, "Invalid or expired refresh token.", 401);
            }

            if (storedToken.accessToken != request.token)
            {
                throw new AppException(AuthDictionary.AUTH003, "Token mismatch.", 401);
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(request.token);
            var sessionClaim = jwtSecurityToken.Claims.FirstOrDefault(c => c.Type == "sessionId")?.Value;

            if (string.IsNullOrEmpty(sessionClaim) || !Guid.TryParse(sessionClaim, out var sessionUid))
            {
                throw new AppException(AuthDictionary.AUTH004, "Invalid token claims.", 401);
            }

            if (!await _sessionRepository.IsSessionActiveAsync(sessionUid))
            {
                throw new AppException(AuthDictionary.AUTH004, "Session inactive.", 401);
            }

            var tokens = await _tokenService.GenerateTokensAsync(storedToken.User, sessionUid);

            storedToken.accessToken = tokens.accessToken;
            storedToken.refreshToken = tokens.refreshToken;
            var expirationDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");
            storedToken.expiration = DateTime.UtcNow.AddDays(expirationDays);

            await _tokenRepository.UpdateTokenAsync(storedToken);

            return tokens;
        }

        public async Task LogoutAsync(Guid sessionUid)
        {
            await _sessionRepository.RevokeSessionAsync(sessionUid);
        }

        public async Task<ValidJWTDTO> ValidateSessionAsync(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
            {
                return new ValidJWTDTO { isValid = false, errorMessage = "Malformed token." };
            }

            var jwtToken = handler.ReadJwtToken(token);
            var isCaducated = jwtToken.ValidTo < DateTime.UtcNow;

            var sessionClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "sessionId")?.Value;
            if (string.IsNullOrEmpty(sessionClaim) || !Guid.TryParse(sessionClaim, out var sessionUid))
            {
                return new ValidJWTDTO { isValid = false, errorMessage = "Invalid claims." };
            }

            var sessionActive = await _sessionRepository.IsSessionActiveAsync(sessionUid);
            if (!sessionActive)
            {
                return new ValidJWTDTO { isValid = false, errorMessage = "Session inactive." };
            }

            return new ValidJWTDTO
            {
                isValid = !isCaducated,
                isCaducated = isCaducated,
                sessionId = sessionUid,
                traceId = "gateway-validation"
            };
        }
    }
}
