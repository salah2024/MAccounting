using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Accounting.Common.Attributes;

/// <summary>
/// Min value for decimal values
/// برای مثال به این اتریبیوت 2 را پاس میدهیم
/// باید اعشار مقدار آمده بیشتر از 2 رقم نباشد
/// decimal count = 2
/// 1 true
/// 1.22 true
/// 1.439 false
/// 1.3349 false
/// </summary>
public class DecimalGreaterThanZeroAttribute : ValidationAttribute
{
    private readonly byte _decimalCount;

    public DecimalGreaterThanZeroAttribute(byte decimalCount)
    {
        _decimalCount = decimalCount;
    }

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

        if (!decimal.TryParse(value.ToString(), out var valueInDecimal))
        {
            return new ValidationResult("Value is not integer");
        }

        // اگر اعشار نداشت
        if (valueInDecimal % 1 == 0 && valueInDecimal > 0)
        {
            return ValidationResult.Success;
        }

        // 1.2300
        var decimalInString = valueInDecimal.ToString(CultureInfo.InvariantCulture);

        // 23000
        var decimalPart = decimalInString.Split('.').Last();

        // برای مثال مقدار پارامتر ورودی 2 است و تعداد اعشار مقدار وارد شده توسط
        // کاربر هم 2 رقم باشد وارد این ایف نمیشود
        if (decimalPart.Length > _decimalCount)
        {
            return new ValidationResult(ErrorMessage ?? $"Decimal count must be equal or less than {_decimalCount}");
        }

        return ValidationResult.Success;
    }
}