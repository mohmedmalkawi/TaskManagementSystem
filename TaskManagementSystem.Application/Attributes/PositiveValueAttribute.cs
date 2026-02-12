using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Exceptions;

namespace TaskManagmentSystem.Application.Attributes
{
    public class PositiveAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            var memberName = context.MemberName ?? "Field";

            if (value is null || !IsGreaterThanZero(value))
            {
                throw new RequestValidationException(ApplicationErrors.InvalidValue(context.MemberName!));
            }

            return ValidationResult.Success;
        }

        private static bool IsGreaterThanZero(object value)
        {
            return value switch
            {
                int i => i > 0,
                long l => l > 0L,
                decimal d => d > 0m,
                double db => db > 0.0,
                float f => f > 0.0f,
                short s => s > 0,
                _ => false // Returns false for non-numeric types
            };
        }
    }
}
