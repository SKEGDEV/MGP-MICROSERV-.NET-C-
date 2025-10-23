
namespace BUCKET_API.CORE.Dictionaries
{
    public class ErrorDictionary
    {
        private Dictionary<string, string> Errors = new Dictionary<string, string>
        {
            {"FL001","File already exist, we can't replace it if you don't use the right method"},
            {"FL002","File don't exist in this server, please contact with developer the email is: skegdeveloper@gmail.com"},
            {"FL003","An internal server error ocurred, a email sended to developer, if you want contact with him email is: skegdeveloper@gmail.com"}
        };
        public string FL001 = "FL001";
        public string FL002 = "FL002";
        public string FL003 = "FL003";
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
