
using AUTH_API.CORE.Dictionaries;
using System.ComponentModel.DataAnnotations;

namespace AUTH_API.CORE.DTOs.Request
{
    public class SigningRequestDTO
    {
        [EmailAddress(ErrorMessage = ValidationDictionary.VAL002)]
        public string? email { get; set; }
        public string? sessionName { get; set; }

        [Required(ErrorMessage = ValidationDictionary.VAL001)]
        public string password { get; set; }

        [Required(ErrorMessage = ValidationDictionary.VAL001)]
        public string clientName { get; set; }
    }
}
