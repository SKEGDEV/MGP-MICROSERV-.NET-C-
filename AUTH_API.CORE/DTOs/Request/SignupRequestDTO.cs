using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AUTH_API.CORE.Dictionaries;
using System.ComponentModel.DataAnnotations;

namespace AUTH_API.CORE.DTOs.Request
{
    public class SignupRequestDTO
    {
        [EmailAddress(ErrorMessage = ValidationDictionary.VAL002)]
        public string? email { get; set; }

        public string? userSessionName { get; set; }

        [Required(ErrorMessage = ValidationDictionary.VAL001)]
        public string userFullName { get; set; }

        [Required(ErrorMessage = ValidationDictionary.VAL001)]
        [MinLength(8, ErrorMessage = ValidationDictionary.VAL003)]
        public string userPassword { get; set; }
    }
}
