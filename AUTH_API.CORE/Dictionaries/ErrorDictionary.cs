
namespace AUTH_API.CORE.Dictionaries
{
    public class ErrorDictionary
    {
        private Dictionary<string, string> Errors = new Dictionary<string, string>
        {
            {"SYS001","Internal Server Error. Please contact admin."},
            {"SYS002","Invalid request payload."}
        };
        public const string SYS001 = "SYS001";
        public const string SYS002 = "SYS002";
        public string GetError(string code)
        {
            if (Errors.ContainsKey(code))
            {
                return Errors[code];
            }
            return "Error not found";
        }
    }
}
