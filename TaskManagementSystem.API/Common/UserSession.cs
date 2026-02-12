using TaskManagmentSystem.Application.Interfaces;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagementSystem.API.Common
{
    public class UserSession : IUserSession
    {
        private readonly IHttpContextAccessor _ctx;
        public UserSession(IHttpContextAccessor ctx) => _ctx = ctx;

        public int UserId => (int)_ctx.HttpContext!.Items[nameof(UserId)]!;
        public UserRole UserRole => (UserRole)_ctx.HttpContext!.Items[nameof(UserRole)]!;
    }
}
