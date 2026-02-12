using TaskManagmentSystem.Application.Attributes;
using TaskManagmentSystem.Domain.Constants;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.DTOs.Requests.User
{
    public class CreateUserRequest
    {
        [RequiredField]
        [MaxStringLength(UserConstraints.NameMaxLength)]
        [MinStringLength(UserConstraints.NameMinLength)]
        public string? Name { get; set; }

        [RequiredField]
        [ValidateEmailAddress]
        [MaxStringLength(UserConstraints.EmailMaxLength)]
        public string? Email { get; set; }

        [RequiredField]
        [ValidateEnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }
    }
}
