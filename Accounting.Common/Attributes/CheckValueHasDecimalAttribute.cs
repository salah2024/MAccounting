using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Accounting.Common.Constants;

namespace Accounting.Common.Attributes;

// اگر ارز جاری سیستم اعشار نداشته باشد و مقدار آمده اعشار داشته باشد اعتبار سنجی را فالس میکنیم
[AttributeUsage(AttributeTargets.Property)]
public class CheckValueHasDecimalAttribute : ValidationAttribute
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

        // Remove trailing zeros
        // https://stackoverflow.com/questions/4525854
        // 1.2300 => 1.23
        // 2.00 => 2
        var decimalInString = valueInNumber.ToString("G29", CultureInfo.InvariantCulture);

        if (!ConstantKeys.CurrentSystemCurrencyHasDecimal && decimalInString.Contains("."))
        {
            return new ValidationResult(ErrorMessage ?? "Value shouldn't have decimal value");
        }

        return ValidationResult.Success;
    }
}