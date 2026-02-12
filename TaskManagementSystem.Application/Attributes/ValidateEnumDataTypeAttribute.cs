using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Exceptions;

namespace TaskManagmentSystem.Application.Attributes
{
    public sealed class ValidateEnumDataTypeAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public ValidateEnumDataTypeAttribute(Type enumType)
        {
            _enumType = enumType;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
            => value == null || Enum.IsDefined(_enumType, value)
                ? ValidationResult.Success
                : throw new RequestValidationException(ApplicationErrors.InvalidValue(context.MemberName!));
    }
}
