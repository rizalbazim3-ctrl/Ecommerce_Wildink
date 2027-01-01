using Microsoft.AspNetCore.Diagnostics;
using OrderService.Application.Exceptions;

namespace OrderService.Api.ExceptionHandlers
{
    public class GlobalExceptionHandler :IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not ExternalServiceException)
                return false;

            httpContext.Response.StatusCode =
                StatusCodes.Status503ServiceUnavailable;

            await httpContext.Response.WriteAsJsonAsync(
                new
                {
                    message = "A dependent service is temporarily unavailable."
                }, cancellationToken);

            return true;
        }
    }
}
