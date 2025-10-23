
namespace AUTH_API.DOMAIN.Entities
{
    public class RestoreCode
    {
        public Guid restoreUID { get; set; }
        public Guid userUID { get; set; }
        public string code { get; set; }
        public DateTime expiration { get; set; }
        public bool isUsed { get; set; }

        public User User { get; set; }
    }
}
