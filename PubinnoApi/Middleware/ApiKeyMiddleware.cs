namespace PubinnoPourService.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _apiKey;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _apiKey = config["ApiKey"];
    }

    public async Task Invoke(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("X-API-Key", out var key))
        {
            context.Response.StatusCode = 401;
            return;
        }

        if (_apiKey != key)
        {
            context.Response.StatusCode = 403;
            return;
        }

        await _next(context);
    }
}