using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Exceptions;

namespace TaskManagmentSystem.Application.Attributes
{
    internal class ValidateEmailAddressAttribute : ValidationAttribute
    {
        private static readonly EmailAddressAttribute _email = new();

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
            => _email.IsValid(value)
            ? ValidationResult.Success
            : throw new RequestValidationException(ApplicationErrors.InvalidEmail(context.MemberName!));
    }
}
