using System.Text;
using InventoryLoggingAPI.Data;
using InventoryLoggingAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InventoryLoggingAPI.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/openapi"))
            {
                await _next(context);
                return;
            }

            var request = context.Request;

            request.EnableBuffering(); 

            string requestBody = "";

            if (request.ContentLength > 0 && request.Body.CanRead)
            {
                request.Body.Position = 0;

                using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                requestBody = await reader.ReadToEndAsync();
                request.Body.Position = 0; 
            }

            var originalResponseBody = context.Response.Body;

            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                await _next(context);

                context.Response.Body.Seek(0, SeekOrigin.Begin);

                string responseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);

               
                var ipAddress = context.Connection.RemoteIpAddress?.ToString();
                ipAddress = ipAddress == "::1" ? "127.0.0.1" : ipAddress; 

                var userName = context.User?.Identity?.Name ?? "Unknown User"; 

                var actionName = GetActionName(request.Method, request.Path); 

                var log = new ApiLog
                {
                    IpAddress = ipAddress,
                    Method = request.Method,
                    Path = request.Path,
                    RequestBody = requestBody,
                    ResponseBody = responseBody,
                    StatusCode = context.Response.StatusCode,
                    CreatedAt = DateTime.UtcNow,
                    UserName = userName,
                    ActionName = actionName
                };

                dbContext.ApiLogs.Add(log);
                await dbContext.SaveChangesAsync();

                await responseBodyStream.CopyToAsync(originalResponseBody); 
            }
            finally
            {
                context.Response.Body = originalResponseBody; 
            }
        }

        
        private string GetActionName(string method, PathString path)
        {
            var pathValue = path.Value?.ToLower() ?? "";

            if (method == "POST" && pathValue.Contains("add"))
                return "Add Inventory";

            if (method == "PUT" && pathValue.Contains("update"))
                return "Update Inventory";

            if (method == "DELETE" && pathValue.Contains("delete"))
                return "Delete Inventory";

            if (method == "GET" && pathValue.Contains("get-all"))
                return "Get All Inventory";

            if (method == "GET" && pathValue.Contains("get-by-id"))
                return "Get Inventory By Id";

            return $"{method} {path}";
        }
    }
}