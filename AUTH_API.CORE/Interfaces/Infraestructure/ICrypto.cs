
namespace AUTH_API.CORE.Interfaces.Infraestructure
{
    public interface ICrypto
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }
}
