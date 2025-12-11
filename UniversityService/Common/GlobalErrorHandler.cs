using System.Net;
using System.Text.Json;

namespace UniversityService.Common;

public class GlobalErrorHandler : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = ApiResponse<object>.Fail($"Internal Server Error: {exception.Message}");
        
        // In production, you might want to hide the exception message or log it securely
        // For now, we return it as requested.

        var json = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(json);
    }
}
