
namespace AUTH_API.CORE.DTOs.Request
{
    public class SigningRequestDTO
    {
        public string? email { get; set; }
        public string? sessionName { get; set; }
        public string password { get; set; }
        public string clientName { get; set; }
    }
}
