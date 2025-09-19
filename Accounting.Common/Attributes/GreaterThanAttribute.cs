using System.ComponentModel.DataAnnotations;

namespace Accounting.Common.Attributes;

public class GreaterThanAttribute(string otherPropertyName, bool timeMaxValue = false) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }
        var otherProperty = validationContext.ObjectType.GetProperty(otherPropertyName);

        if (otherProperty is null)
        {
            throw new InvalidOperationException(nameof(otherProperty));
        }

        var otherPropertyValue = otherProperty.GetValue(validationContext.ObjectInstance, null);
        if (otherPropertyValue != null)
        {
            var otherPropertyDateTime = DateTime.Parse(otherPropertyValue.ToString());
            var valueInDateTime = DateTime.Parse(value.ToString());
            if (timeMaxValue)
            {
                valueInDateTime = valueInDateTime.AddDays(1).AddTicks(-1);
            }

            if (valueInDateTime <= otherPropertyDateTime)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} must be greater than {otherProperty.Name}.");
            }
        }

        return ValidationResult.Success;
    }
}