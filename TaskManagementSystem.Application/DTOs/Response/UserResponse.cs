using TaskManagmentSystem.Application.DTOs.Filters;

namespace TaskManagmentSystem.Application.DTOs.Response
{
    public class UserResponse : UserFilter
    {
        public int Id { get; set; }
    }
}
