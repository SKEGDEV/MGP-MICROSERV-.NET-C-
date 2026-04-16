namespace AUTH_API.CORE.Dictionaries
{
    public class ValidationDictionary
    {
        private Dictionary<string, string> Errors = new Dictionary<string, string>
        {
            {"VAL001", "The field is required."},
            {"VAL002", "Invalid email format."},
            {"VAL003", "The password must be at least 8 characters long."},
            {"VAL004", "Invalid session method format."}
        };
        public const string VAL001 = "VAL001";
        public const string VAL002 = "VAL002";
        public const string VAL003 = "VAL003";
        public const string VAL004 = "VAL004";
        
        public string GetError(string code)
        {
            if (Errors.ContainsKey(code))
            {
                return Errors[code];
            }
            return "Validation error not found";
        }
    }
}
