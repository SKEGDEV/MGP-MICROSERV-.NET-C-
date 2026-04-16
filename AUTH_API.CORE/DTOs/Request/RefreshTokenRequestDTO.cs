using AUTH_API.CORE.Dictionaries;
using System.ComponentModel.DataAnnotations;

namespace AUTH_API.CORE.DTOs.Request
{
    public class RefreshTokenRequestDTO
    {
        [Required(ErrorMessage = ValidationDictionary.VAL001)]
        public string token { get; set; }

        [Required(ErrorMessage = ValidationDictionary.VAL001)]
        public string refreshToken { get; set; }
    }
}
