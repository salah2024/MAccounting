using System.ComponentModel.DataAnnotations;
using Accounting.Common.Constants;

namespace Accounting.Common.Attributes;

public class CheckValueTypesAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        var valueInGuid = Guid.Parse(value.ToString());

        if (valueInGuid == ConstantKeys.BaseInfoPercentId || valueInGuid == ConstantKeys.BaseInfoCurrentSystemCurrencyId)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult("Value is not value type");
    }
}