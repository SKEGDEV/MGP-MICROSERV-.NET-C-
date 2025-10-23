
namespace AUTH_API.CORE.DTOs.Request
{
    public class RequestUpdateUserDTO
    {
        public string email { get; set; }
        public string userSessionMethod { get; set; }
        public string userFullName { get; set; }
        public int userStatusId { get; set; }
    }
}
