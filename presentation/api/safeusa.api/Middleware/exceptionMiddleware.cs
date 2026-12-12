using FluentValidation;
using safeusa.application.Exceptions;
using safeusa.domain;

namespace safeusa.api.Middleware
{
    /// <summary>Turns exceptions into clear HTTP answers, so controllers don't need try/catch.</summary>
    public class exceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<exceptionMiddleware> _log;

        public exceptionMiddleware(RequestDelegate next, ILogger<exceptionMiddleware> log)
        {
            _next = next;
            _log = log;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException e)          // FluentValidation (ValidationBehaviour)
            {
                await Write(context, StatusCodes.Status400BadRequest,
                    new { errors = e.Errors.Select(x => x.ErrorMessage).Distinct() });
            }
            catch (DomainException e)              // a business rule was broken
            {
                await Write(context, StatusCodes.Status400BadRequest, new { errors = new[] { e.Message } });
            }
            catch (NotFoundException e)            // missing, or belongs to another user
            {
                await Write(context, StatusCodes.Status404NotFound, new { errors = new[] { e.Message } });
            }
            catch (UnauthorizedAccessException)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            }
            catch (Exception e)
            {
                _log.LogError(e, "Unhandled error");
                await Write(context, StatusCodes.Status500InternalServerError,
                    new { errors = new[] { "Something went wrong. Please try again." } });
            }
        }

        private static Task Write(HttpContext context, int status, object body)
        {
            context.Response.StatusCode = status;
            return context.Response.WriteAsJsonAsync(body);
        }
    }
}
