using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.DTOs.Filters
{
    public class UserFilter
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public UserRole? Role { get; set; }
    }
}
