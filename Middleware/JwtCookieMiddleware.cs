using PolicyPro.Services;

namespace PolicyPro.Middleware;

public class JwtCookieMiddleware
{
    private readonly RequestDelegate _next;

    public JwtCookieMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, JwtService jwtService)
    {
        // Read JWT from the HttpOnly cookie named "jwt"
        var token = context.Request.Cookies["jwt"];

        if (!string.IsNullOrEmpty(token))
        {
            var principal = jwtService.ValidateToken(token);
            if (principal != null)
            {
                // Set the user identity so [Authorize] and User.Identity work
                context.User = principal;
            }
        }

        await _next(context);
    }
}