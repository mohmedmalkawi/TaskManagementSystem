using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Domain.Entities;

namespace TaskManagmentSystem.Application.Extensions
{
    public static class UserExtensions
    {
        public static IQueryable<User> ApplyUserFilter(this IQueryable<User> query, UserFilter? filter)
        {
            if (filter is null) return query;

            return query.Where(user =>
                (string.IsNullOrEmpty(filter.Name) || user.Name!.Contains(filter.Name)) &&
                (string.IsNullOrEmpty(filter.Email) || user.Email!.Contains(filter.Email)) &&
                (!filter.Role.HasValue || user.Role == filter.Role));
        }
    }
}
