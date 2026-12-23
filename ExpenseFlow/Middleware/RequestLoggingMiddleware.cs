using System.Diagnostics;
using System.Security.Claims;

namespace ExpenseFlow.Middleware
{
    // Writes one log line for every page or Ajax request: who, what, result and time taken.
    // It never logs form data, query strings, emails or passwords.
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next; // the next middleware in the pipeline
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // ASP.NET Core calls this method once for every request.
        public async Task InvokeAsync(HttpContext context)
        {
            string method = context.Request.Method;
            string path = context.Request.Path.ToString();

            // CSS, JavaScript and image files would fill the log, so let them pass without a line.
            // A SignalR connection is one request that stays open as long as the page,
            // so its time would mean nothing.
            if (Path.HasExtension(path) || context.Request.Path.StartsWithSegments("/notificationHub"))
            {
                await _next(context);
                return;
            }

            // ----- Before: the request is going in -----
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await _next(context); // run the rest of the pipeline, including the controller
            }
            catch (Exception)
            {
                _logger.LogError("{Method} {Path} failed after {Time} ms",
                    method, path, stopwatch.ElapsedMilliseconds);
                throw; // we only log the error, the error page still handles it
            }

            // ----- After: the response is coming back -----
            // The user is known only now, because authentication ran inside _next.
            string userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "guest";

            _logger.LogInformation("{Method} {Path} returned {StatusCode} in {Time} ms (user: {UserId})",
                method, path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds, userId);
        }
    }
}
