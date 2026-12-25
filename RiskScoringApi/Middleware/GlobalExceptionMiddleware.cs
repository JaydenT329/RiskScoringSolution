using System.Net;
using System.Text.Json;

// GlobalExceptionMiddleware.cs acts as an outer safety net wrapped around the entire API
// if an unexpected error occurs anywhere in the controllers or services, it catches the crash
// logs it and return a clean 500 JSON error instead of ugly HTML or raw stack traces
// every incoming HTTP request travels down a chain of middleware components in the exact order you register them in Porgram.cs


namespace RiskScoringApi.Middleware
{
    // pointer to the next middleware/controller in the pipline
    private readonly RequestDelegate _next;
    // structured logger for recording crash details
    private readonly ILoddger<GlobalExceptionMiddleware> _logger;
    // ASP.Net automatically injects _next (the rest of the app) and '_logger' at startup
    public GlobalExceptionMiddleware(RequestDelegate next, ILoddger<GlobalExceptionMiddleware> loddger)
    {
        _next = next; // as a function representing "every step that comes after this middleware'
        _logger = Logger;
    }


    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            context.Response.ContectType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new {Error = "An unexpected server error", Detail = ex.Message };
            await context.Response.WriteAsJsonAsync(JsonSerializer.Serialize(response));
        }
    }
}