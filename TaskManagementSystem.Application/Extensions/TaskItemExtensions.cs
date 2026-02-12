using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.Interfaces;
using TaskManagmentSystem.Domain.Entities;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.Extensions
{
    public static class TaskItemExtensions
    {
        public static IQueryable<TaskItem> ApplyTaskItemFilter(
        this IQueryable<TaskItem> query,
        TaskItemFilter? filter, IUserSession session)
        {

            if (filter == null) return query;

            if (session.UserRole == UserRole.User)
            {
                query = query.Where(x => x.OwnerUserId == session.UserId);
            }

            if (!string.IsNullOrWhiteSpace(filter.Title))
            {
                query = query.Where(x => x.Title != null && x.Title.Equals(filter.Title, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filter.ReferenceCode))
            {
                var refCode = filter.ReferenceCode.Trim().ToUpper();
                query = query.Where(x => x.ReferenceCode != null && x.ReferenceCode.Equals(filter.ReferenceCode, StringComparison.OrdinalIgnoreCase));
            }

            if (filter.OwnerUserId.HasValue)
            {
                query = query.Where(x => x.OwnerUserId == filter.OwnerUserId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(x => x.Status == filter.Status.Value);
            }

            return query;
        }
    }
}
