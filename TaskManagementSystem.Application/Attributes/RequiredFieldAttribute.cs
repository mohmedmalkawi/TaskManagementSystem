using System.Collections;
using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Exceptions;

namespace TaskManagmentSystem.Application.Attributes
{
    public class RequiredFieldAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            var memberName = context.MemberName ?? "Field";

            if (IsEmpty(value))
            {
                throw new RequestValidationException(ApplicationErrors.MissingRequiredField(memberName));
            }

            return ValidationResult.Success;
        }

        private static bool IsEmpty(object? value)
        {
            if (value is null) return true;

            return value switch
            {
                string s => string.IsNullOrWhiteSpace(s),
                Guid g => g == Guid.Empty,
                DateTime d => d == default,
                IEnumerable enumerable => !enumerable.Cast<object>().Any(),
                int i => i == 0,
                long l => l == 0,
                _ => false
            };
        }
    }
}
