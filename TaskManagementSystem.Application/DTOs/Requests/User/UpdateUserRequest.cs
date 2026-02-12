using TaskManagmentSystem.Application.Attributes;

namespace TaskManagmentSystem.Application.DTOs.Requests.User
{
    public class UpdateUserRequest : CreateUserRequest
    {
        [RequiredField]
        [Positive]
        public int Id { get; set; }
    }
}
