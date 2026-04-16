namespace AUTH_API.CORE.Dictionaries
{
    public class AuthDictionary
    {
        private Dictionary<string, string> Errors = new Dictionary<string, string>
        {
            {"AUTH001", "Invalid credentials or user not found."},
            {"AUTH002", "Account is disabled or inactive."},
            {"AUTH003", "Invalid or expired token."},
            {"AUTH004", "Session is not active or invalid."},
            {"AUTH005", "User already exists with this email or session name."}
        };
        public const string AUTH001 = "AUTH001";
        public const string AUTH002 = "AUTH002";
        public const string AUTH003 = "AUTH003";
        public const string AUTH004 = "AUTH004";
        public const string AUTH005 = "AUTH005";
        
        public string GetError(string code)
        {
            if (Errors.ContainsKey(code))
            {
                return Errors[code];
            }
            return "Auth error not found";
        }
    }
}
