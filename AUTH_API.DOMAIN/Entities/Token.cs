
namespace AUTH_API.DOMAIN.Entities
{
    public class Token
    {
        public Guid tokenUID { get; set; }
        public string userUID { get; set; }
        public string? accessToken { get; set; }
        public string? refreshToken { get; set; }
        public DateTime? expiration { get; set; }
        public User? User { get; set; }
    }
}
