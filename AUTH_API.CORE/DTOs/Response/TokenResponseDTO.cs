namespace AUTH_API.CORE.DTOs.Response
{
    public class TokenResponseDTO
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public int expiresIn { get; set; } // minutes
    }
}
