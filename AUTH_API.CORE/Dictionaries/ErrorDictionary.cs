
namespace AUTH_API.CORE.Dictionaries
{
    public class ErrorDictionary
    {
        private Dictionary<string, string> Errors = new Dictionary<string, string>
        {
            {"AUTH001","File already exist, we can't replace it if you don't use the right method"},
            {"AUTH002","File don't exist in this server, please contact with developer the email is: skegdeveloper@gmail.com"},
            {"AUTH003","An internal server error ocurred, a email sended to developer, if you want contact with him email is: skegdeveloper@gmail.com"}
        };
        public const string AUTH001 = "AUTH001";
        public const string AUTH002 = "AUTH002";
        public const string AUTH003 = "AUTH003";
        public string GetError(string code)
        {
            if (Errors.ContainsKey(code))
            {
                return Errors[code];
            }
            return "Error not finded";
        }
    }
}
