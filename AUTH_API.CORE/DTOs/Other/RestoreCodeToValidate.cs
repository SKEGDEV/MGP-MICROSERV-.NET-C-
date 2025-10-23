
namespace AUTH_API.CORE.DTOs.Other
{
    public class RestoreCodeToValidate
    {
        public bool isUsed { get; set; }
        public DateTime expiration { get; set; }
    }
}
