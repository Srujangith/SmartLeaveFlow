using System.Diagnostics;

namespace SmartLeaveFlow.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var start = Stopwatch.StartNew();

            Console.WriteLine($"Request: {context.Request.Path}");

            await _next(context);

            start.Stop();

            Console.WriteLine($"Response Time: {start.ElapsedMilliseconds} ms");
        }
    }
}