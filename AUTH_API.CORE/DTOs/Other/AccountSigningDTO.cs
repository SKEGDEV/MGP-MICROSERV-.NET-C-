
namespace AUTH_API.CORE.DTOs.Other
{
    public class AccountSigningDTO
    {
        public Guid userUID { get; set; }
        public string userFullName { get; set; }
        public string userPassword { get; set; }
        public int userStatusId { get; set; }
        public string userStatusName { get; set; }
        public string userStatusDescription { get; set; }
    }
}
