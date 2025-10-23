
namespace AUTH_API.CORE.DTOs.Other
{
    public class NewRestoreCodeDTO
    {
        public Guid userUID { get; set; }
        public string code { get; set; }
        public DateTime expiration { get; set; }
    }
}
