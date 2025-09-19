using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Common.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class RequiredList : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IEnumerable list && !list.Cast<object>().Any())
        {
            return new ValidationResult($"{validationContext.DisplayName} cannot be empty.");
        }

        return ValidationResult.Success;
    }
}