
namespace AUTH_API.DOMAIN.Entities
{
    public class ClientSSO
    {
        public Guid clientUID { get; set; }
        public string clientName { get; set; }
        public string clientSecret { get; set; }
        public string clientCode { get; set; }
        public bool isActive { get; set; }
    }
}
