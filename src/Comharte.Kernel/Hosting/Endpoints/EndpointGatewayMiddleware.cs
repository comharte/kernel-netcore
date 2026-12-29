namespace Comharte.Kernel.Hosting.Endpoints;

internal class EndpointGatewayMiddleware(RequestDelegate next, ILogger<EndpointGatewayMiddleware> logger)
{
    private record GatewayFailureResponse
    {
        public required string Code { get; init; }
        public required string Message { get; init; }
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "An unhandled exception occurred while processing the request.");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new GatewayFailureResponse
            {
                Code = "INTERNAL_ERROR",
                Message = "An unexpected error occurred."
            });
        }
    }
}
