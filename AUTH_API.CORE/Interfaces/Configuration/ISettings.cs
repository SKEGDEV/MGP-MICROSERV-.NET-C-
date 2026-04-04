

namespace AUTH_API.CORE.Interfaces.Configuration
{
    public interface ISettings
    {
        string secretKey { get; set; }
        int tokenExpirationHours { get; set; }
    }
}
