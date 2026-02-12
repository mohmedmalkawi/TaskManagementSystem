using System;
using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Exceptions;

namespace TaskManagmentSystem.Application.Attributes
{
    public sealed class MaxStringLengthAttribute : MaxLengthAttribute
    {
        private readonly int _max;
        public MaxStringLengthAttribute(int max) : base(max) 
        {
            _max = max;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
            => base.IsValid(value)
                ? ValidationResult.Success
                : throw new RequestValidationException(ApplicationErrors.ExceedLengthLimit(context.MemberName!, _max));
    }
}
