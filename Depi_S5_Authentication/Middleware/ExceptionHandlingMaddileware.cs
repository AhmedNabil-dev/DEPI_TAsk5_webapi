using DEPI_Session3_Web.Error;

namespace DEPI_Session3_Web.Middleware
{
    public class ExceptionHandlingMaddileware(RequestDelegate next ,ILogger<ExceptionHandlingMaddileware> logger , IHostEnvironment environment )
    {

       public async Task InvockAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                if(context.Response.HasStarted)
                {
                    logger.LogError(ex,
                        "Request {TraceId} failed after the response started; the response cannot be replaced",
                        context.TraceIdentifier);
                    throw;
                }
                logger.LogError(ex,
                   "Unhandled exception while the processing request {TraceId}",
                   context.TraceIdentifier);

                logger.LogError(ex,
              "Unhandled exception while the processing request {TraceId}",
              context.TraceIdentifier);

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.Headers["X-Request-Id"] = context.TraceIdentifier;

                var problem = ExceptionPloplemDetailsFactory.Create(ex, context, environment);


                await context.Response.WriteAsJsonAsync(
                   problem,
                   options: null,
                   contentType: "application/problem+json",
                   cancellationToken: context.RequestAborted
                   );

            }

        }

    }
}
