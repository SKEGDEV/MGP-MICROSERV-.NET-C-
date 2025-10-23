
namespace AUTH_API.CORE.DTOs.Response
{
    public class LoginResponseDTO
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public string welcomeMessage { get; set; }
        public int expiresIn { get; set; }
    }
}
