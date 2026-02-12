using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Exceptions;

namespace TaskManagmentSystem.Application.Attributes
{
    public sealed class MinStringLengthAttribute : MinLengthAttribute
    {
        private readonly int _min;
        public MinStringLengthAttribute(int min) : base(min) 
        {
            _min = min;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
            => base.IsValid(value)
                ? ValidationResult.Success
                : throw new RequestValidationException(ApplicationErrors.BelowMinimumLength(context.MemberName!, _min));
    }

}
