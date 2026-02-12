using System.Net;
using TaskManagementSystem.API.Common;
using TaskManagmentSystem.Application;
using TaskManagmentSystem.Application.Exceptions;
using TaskManagmentSystem.Domain.Exceptions;

namespace TaskManagementSystem.API.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessRuleViolationException ex)
            {
                MarkAsBadRequest(context);
                await WriteErrorAsync(context, ex);
            }
            catch (RequestValidationException ex)
            {
                MarkAsBadRequest(context);
                await WriteErrorAsync(context, ex);
            }
            catch (UnauthorizedException ex)
            {
                MarkAsUnauthorized(context);
                await WriteErrorAsync(context, ex);
            }
            catch (ForbiddenException ex)
            {
                MarkAsForbidden(context);
                await WriteErrorAsync(context, ex);
            }
            catch (ConflictException ex)
            {
                MarkAsConflict(context);
                await WriteErrorAsync(context, ex);
            }
            catch (NotFoundException ex)
            {
                MarkAsNotFound(context);
                await WriteErrorAsync(context, ex);
            }
            catch (Exception ex)
            {
                MarkAsInternalServerError(context);
                await WriteErrorAsync(context, ex);
            }
        }

        private async Task WriteErrorAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception,
              "Exception occurred :: Method={Method} Path={Path}",
              context.Request.Method,
              context.Request.Path
          );
            context.Response.ContentType = "application/json";

            var result = Result<object>.Failure(exception.Message);

            if (context.Response.StatusCode == StatusCodes.Status500InternalServerError)
            {
                result = Result<object>.Failure(ApplicationErrors.InternalServerError);
            }

            await context.Response.WriteAsJsonAsync(result);
        }

        private static void MarkAsBadRequest(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
        }

        private static void MarkAsUnauthorized(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        }

        private static void MarkAsForbidden(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
        }

        private static void MarkAsNotFound(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
        }

        private static void MarkAsConflict(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
        }

        private static void MarkAsInternalServerError(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }
    }
}
