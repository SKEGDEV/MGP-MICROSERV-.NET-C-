
namespace AUTH_API.CORE.DTOs.Request
{
    public class RestoreAccountRequestDTO
    {
        public string? email { get; set; }
        public string? userSessionName { get; set; }
        public string code { get; set; }
    }
}
