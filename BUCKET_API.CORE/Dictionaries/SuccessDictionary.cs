
namespace BUCKET_API.CORE.Dictionaries
{
    public class SuccessDictionary
    {
        private Dictionary<string, string> Successes = new Dictionary<string, string>
        {
            {"SFL001","File uploaded successfully"},
            {"SFL002","File deleted successfully"},
            {"SFL003","File replaced successfully"}
        };
        public string SFL001 = "FL001";
        public string SFL002 = "FL002";
        public string SFL003 = "FL003";
        public string GetMessage(string code)
        {
            if (Successes.ContainsKey(code))
            {
                return Successes[code];
            }
            return "Operation aplicated successfully";
        }
    }
}
