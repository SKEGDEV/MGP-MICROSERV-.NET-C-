using AUTH_API.CORE.DTOs.Other;
using AUTH_API.CORE.Interfaces.Configuration;
using AUTH_API.CORE.Interfaces.Infraestructure;
using JwtCore;

namespace AUTH_API.INFRAESTRUCTURE.Crypto
{

    public class JWTEncryption
    {
        private readonly ISettings _settings;
        private readonly IClientSSORepository _SSOrepository;
        private readonly IUserRepository _userRepository;
        #region public
        public JWTEncryption(ISettings settings, IClientSSORepository repository, IUserRepository userRepository)
        {
            _settings = settings;
            _SSOrepository = repository;
            _userRepository = userRepository;
        }

        public async Task<string> GetJWT(string clientCode, string userSessionMethod)
        {
            string secretKey = await _SSOrepository.GetSecretKeyClientAsync(clientCode);
            long expirationTime = DateTimeOffset.Now.AddHours(_settings.tokenExpirationHours).ToUnixTimeSeconds();
            string traceId = GenerateTraceId(userSessionMethod);
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "exp", expirationTime },
                { "traceId", traceId }
            };
            await _userRepository.UpdateTraceIdUserAsync(traceId, userSessionMethod);
            return JsonWebToken.Encode(payload, secretKey, JwtHashAlgorithm.HS256);
        }
        public async Task<string> GetTraceId(string token, string clientCode)
        {
            string secretKey = await _SSOrepository.GetSecretKeyClientAsync(clientCode);
            Dictionary<string, object> payload = JsonWebToken.DecodeToObject(token, secretKey) as Dictionary<string, object>;
            if (payload != null && payload.ContainsKey("traceId"))
            {
                return payload["traceId"].ToString();
            }
            return "";
        }
        public async Task<ValidJWTDTO> ValidateJWT(string token, string clientCode, string sessionMethod)
        {
            string secretKey = await _SSOrepository.GetSecretKeyClientAsync(clientCode);
        }
        #endregion
        #region private
        private string GenerateTraceId(string sessionMethod)
        {
            string userName = sessionMethod.Contains("@") ? sessionMethod.Split('@')[0] : sessionMethod;
            string date = DateTime.UtcNow.ToString("yyyyMMdd");
            string guid5 = Guid.NewGuid().ToString("N")[..5].ToUpper();

            return $"TRC-{userName.ToUpper()}-{date}-{guid5}";
        }
        #endregion
    }
}
