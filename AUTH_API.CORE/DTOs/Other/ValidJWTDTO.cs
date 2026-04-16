

namespace AUTH_API.CORE.DTOs.Other
{
    public class ValidJWTDTO
    {
        public string errorMessage { get; set; } = string.Empty;
        public string traceId { get; set; } = string.Empty;
        public Guid sessionId { get; set; }
        public bool isValid { get; set; } = false;
        public bool isCaducated { get; set; } = false;
        public string tokenRefresh { get; set; } = string.Empty;
    }
}
