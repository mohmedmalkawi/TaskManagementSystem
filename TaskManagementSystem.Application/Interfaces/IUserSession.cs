using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.Interfaces
{
    public interface IUserSession
    {
        int UserId { get; }
        UserRole UserRole { get; }
    }
}
