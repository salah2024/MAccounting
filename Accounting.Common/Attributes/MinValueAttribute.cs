using System.ComponentModel.DataAnnotations;

namespace Accounting.Common.Attributes;

public class MinValueAttribute(int minValue) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // این اتریبیوت وظیفه ی بررسی نال بودن را ندارد
        // پس اگر مقدار آمده نال بود
        // Success
        // برگشت میدهیم
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (!decimal.TryParse(value.ToString(), out var valueInNumber))
        {
            return new ValidationResult("Value is not number");
        }

        return minValue > valueInNumber
            ? new ValidationResult(ErrorMessage ?? $"Value must be equal or greater than {minValue}.")
            : ValidationResult.Success;
    }
}