using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SmartLeaveFlow.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // SAFE SESSION ACCESS (prevents crash)
            var role = context.Session.GetString("Role");

            if (!path.Contains("auth") && string.IsNullOrEmpty(role))
            {
                context.Response.Redirect("/Auth/Register");
                return;
            }

            await _next(context);
        }
    }
}