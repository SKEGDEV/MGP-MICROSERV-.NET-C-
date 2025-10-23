
namespace BUCKET_API.CORE.DTOs.Response
{
    public class ResponseDTO<T>
    {
        public bool success { get; set; }
        public int statusCode { get; set; }
        public string message { get; set; }
        public T? data { get; set; }
        public List<ErrorDTO>? errors { get; set; }
        public string? traceId { get; set; }
    }
}
