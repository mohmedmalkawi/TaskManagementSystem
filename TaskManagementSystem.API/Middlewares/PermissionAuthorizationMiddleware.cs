using TaskManagementSystem.API.Attributes;
using TaskManagementSystem.API.Common;
using TaskManagmentSystem.Application;
using TaskManagmentSystem.Application.Authorization;
using TaskManagmentSystem.Application.Exceptions;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagementSystem.API.Middlewares
{
    public class PermissionAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        public PermissionAuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var userId = ParseUserId(GetHeaderValue(context, ApiHeaderNames.UserId));

            var userRole = ParseUserRole(GetHeaderValue(context, ApiHeaderNames.UserRole));

            SetUserContext(context, userId, userRole);

            EnsureHasPermission(context, userRole);

            await _next(context);
        }

        private static string GetHeaderValue(HttpContext context, string headerName)
        {
            if (context.Request.Headers.TryGetValue(headerName, out var value))
            {
                return value.ToString();
            }

            throw new RequestValidationException(ApplicationErrors.MissingRequiredHeader(headerName));
        }

        private static UserRole ParseUserRole(string roleStr)
        {
            if (Enum.TryParse<UserRole>(roleStr, true, out var role))
            {
                return role;
            }

            throw new UnauthorizedException(ApplicationErrors.InvalidUserRole(roleStr));
        }

        private static int ParseUserId(string userIdStr)
        {
            if (Enum.TryParse<int>(userIdStr, true, out var id))
                return id;

            throw new UnauthorizedException(ApplicationErrors.InvalidUserRole(userIdStr));
        }

        private static void SetUserContext(HttpContext context, int userId, UserRole userRole)
        {
            context.Items[ApiHeaderNames.UserId] = userId;
            context.Items[ApiHeaderNames.UserRole] = userRole;
        }

        private static void EnsureHasPermission(HttpContext context, UserRole userRole)
        {
            var endpoint = context.GetEndpoint();
            var permissionAttr = endpoint?.Metadata.GetMetadata<RequiresPermissionAttribute>();
            
            if (!RolePermissions.PermissionsByRole.TryGetValue(userRole, out var permissions) ||
                !permissions.Contains(permissionAttr!.Permission))
            {
                throw new ForbiddenException(ApplicationErrors.AccessDenied);
            }
        }
    }
}
