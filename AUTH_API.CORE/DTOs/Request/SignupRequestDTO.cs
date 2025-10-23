using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AUTH_API.CORE.DTOs.Request
{
    public class SignupRequestDTO
    {
        public string? email { get; set; }
        public string? userSessionName { get; set; }
        public string userFullName { get; set; }
        public string userPassword { get; set; }
    }
}
