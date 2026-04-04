
namespace AUTH_API.DOMAIN.Entities
{
    public class User
    {
        public Guid userUID { get; set; }
        public string email { get; set; }
        public string userSessionName { get; set; }
        public string userFullName { get; set; }
        public string userPassword { get; set; }
        public int userStatusId { get; set; }
        public string userTraceId { get; set; }
        public DateTime userCreatedAt { get; set; }
        public DateTime? userLastLogin { get; set; }

        public UserStatus? UserStatus { get; set; }
    }
}
