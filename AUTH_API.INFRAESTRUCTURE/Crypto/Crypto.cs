using AUTH_API.CORE.Interfaces.Infraestructure;

namespace AUTH_API.INFRAESTRUCTURE.Crypto
{
    public class Crypto : ICrypto
    {
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(password, BCrypt.Net.HashType.SHA256);
        }
        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword, BCrypt.Net.HashType.SHA256);
        }
    }
}
