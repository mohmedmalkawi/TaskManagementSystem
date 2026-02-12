using TaskManagmentSystem.Domain.Constants;
using TaskManagmentSystem.Domain.Entities.Base;
using TaskManagmentSystem.Domain.Enums;
using TaskManagmentSystem.Domain.Errors;
using TaskManagmentSystem.Domain.Exceptions;

namespace TaskManagmentSystem.Domain.Entities
{
    public class User : StatefulEntity
    {
        public string? Name { get; private set; }
        public string? Email { get; private set; }
        public UserRole? Role { get; private set; }

        protected User() { }

        public User(string? name, string? email, UserRole role, int? createdBy = null)
        {
            Validate(name, email, role);

            Name = name!;
            Email = email!;
            Role = role;
            CreatedBy = createdBy;
            CreatedDate = DateTime.Now;
        }

        public void Update(string? name, string? email, UserRole? role, int loggedInUserId)
        {
            Validate(name, email, role);

            Name = name!;
            Email = email!;
            Role = (UserRole)role!;
            UpdatedBy = loggedInUserId;
            UpdatedDate = DateTime.Now;
        }

        public void Delete(int loggedInUserId)
        {
            IsDeleted = true;
            UpdatedBy = loggedInUserId;
            UpdatedDate = DateTime.Now;
        }

        private void Validate(string? name, string? email, UserRole? role)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessRuleViolationException(DomainErrors.MissingRequiredField(nameof(name)));

            if (name.Length > UserConstraints.NameMaxLength)
                throw new BusinessRuleViolationException(DomainErrors.ExceedLengthLimit(nameof(Name), UserConstraints.NameMaxLength));

            if (string.IsNullOrWhiteSpace(email))
                throw new BusinessRuleViolationException(DomainErrors.MissingRequiredField(nameof(Email)));


            if (email.Length > UserConstraints.EmailMaxLength)
                throw new BusinessRuleViolationException(DomainErrors.ExceedLengthLimit(nameof(Email), UserConstraints.EmailMaxLength));

            if (role is null)
                throw new BusinessRuleViolationException(DomainErrors.MissingRequiredField(nameof(Role)));

            if (!Enum.IsDefined(typeof(UserRole), role))
                    throw new BusinessRuleViolationException(DomainErrors.InvalidUserRole(role.ToString()!));
        }
    }
}
