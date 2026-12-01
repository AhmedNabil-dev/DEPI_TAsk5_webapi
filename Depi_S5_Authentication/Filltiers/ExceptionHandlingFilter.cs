using DEPI_Session3_Web.Error;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DEPI_Session3_Web.Filltiers
{
    public class ExceptionHandlingFilter(ILogger<ExceptionHandlingFilter> logger, IHostEnvironment environment) : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.ExceptionHandled)
                return;

            logger.LogError(context.Exception,
                "Unhandled exception in MVC action {ActionName} for request {TraceId}",
                context.ActionDescriptor.DisplayName,
                context.HttpContext.TraceIdentifier);

            var problem = ExceptionPloplemDetailsFactory.Create(context.Exception, context.HttpContext, environment);

            var result = new ObjectResult(problem)
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
            result.ContentTypes.Add("application/problem+json");

            context.Result = result;
            context.ExceptionHandled = true;
        }
    }
}
