
namespace BUCKET_API.CORE.DTOs.Response
{
    public class ErrorDTO
    {
        public string code { get; set; }
        public string message { get; set; }
        public string? target { get; set; }
        public string? traceId { get; set; }
    }
}
