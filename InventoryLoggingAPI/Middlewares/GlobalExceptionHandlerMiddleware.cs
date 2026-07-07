using Newtonsoft.Json;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log the error message and details
            _logger.LogError(ex, "An unexpected error occurred.");

            // Set the response to return a 500 Internal Server Error
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            // Return the error response body
            var errorResponse = new
            {
                statusCode = 500,
                message = "Internal Server Error from the middleware",
                detailedMessage = ex.Message // Send the detailed message for debugging
            };

            await context.Response.WriteAsync(JsonConvert.SerializeObject(errorResponse));
        }
    }
}