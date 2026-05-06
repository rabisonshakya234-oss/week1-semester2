using System.Diagnostics;
using System.Security.Claims;
using week1.Entities;

namespace week1.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var request = context.Request;

            // Get user role or Anonymous
            string userRole = "Anonymous";

            if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                var roleClaim = context.User.Claims.FirstOrDefault((c => c.Type == ClaimTypes.Role));
                userRole = roleClaim != null ? roleClaim.Value : "Authenticated";
            }

            try
            {
               await _next(context); 
            }
            finally
            {
                stopwatch.Stop();

                var logMessage = $"[{DateTime.Now:yyyyy-MM-dd HH:mm:ss}]" +
                                 $" {request.Method} {request.Path} " +
                                 $"User Role: {userRole} " +
                                 $"Status Code: {context.Response.StatusCode} " +
                                 $"Execution Time: {stopwatch.ElapsedMilliseconds} ms";

                _logger.LogInformation(logMessage);
                               
                
            }

        }
    }
    
}