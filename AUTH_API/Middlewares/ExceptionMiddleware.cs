using AUTH_API.CORE.Dictionaries;
using AUTH_API.CORE.Exceptions;
using System.Net;
using System.Text.Json;

namespace AUTH_API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ErrorDictionary errDict, AuthDictionary authDict, ValidationDictionary valDict)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                int statusCode = (int)HttpStatusCode.InternalServerError;
                string errorCode = ErrorDictionary.SYS001;
                string message = errDict.GetError(ErrorDictionary.SYS001);

                if (ex is AppException appEx)
                {
                    statusCode = appEx.StatusCode;
                    errorCode = appEx.ErrorCode;
                    
                    if (errorCode.StartsWith("AUTH"))
                        message = authDict.GetError(errorCode);
                    else if (errorCode.StartsWith("VAL"))
                        message = valDict.GetError(errorCode);
                    else if (errorCode.StartsWith("SYS"))
                        message = errDict.GetError(errorCode);
                    else
                        message = appEx.Message;
                }

                context.Response.StatusCode = statusCode;

                var result = JsonSerializer.Serialize(new
                {
                    Error = errorCode,
                    Message = message
                });

                await context.Response.WriteAsync(result);
            }
        }
    }
}
