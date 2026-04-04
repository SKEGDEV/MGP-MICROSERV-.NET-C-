
namespace AUTH_API.DOMAIN.Entities
{
    public class Session
    {
        public Guid sessionUID { get; set; }
        public Guid clientUID { get; set; }
        public Guid userUID { get; set; }
        public Guid sessionTraceUID { get; set; }
        public bool isActive { get; set; }

        public User? User { get; set; }
        public ClientSSO? ClientSSO { get; set; }
    }
}
