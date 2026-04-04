
namespace AUTH_API.CORE.Interfaces.Infraestructure
{
    public interface IClientSSORepository
    {
        Task<string> GetSecretKeyClientAsync(string clientCode);
    }
}
