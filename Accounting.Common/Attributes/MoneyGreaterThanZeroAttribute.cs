using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Accounting.Common.Constants;

namespace Accounting.Common.Attributes;

/// <summary>
/// مقدار پولی باید بزگتر از صفر باشد
/// </summary>
public class MoneyGreaterThanZeroAttribute : ValidationAttribute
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

        if (!decimal.TryParse(value.ToString(), out var valueInDecimal))
        {
            return new ValidationResult("Value is not decimal");
        }

        // اگر اعشار نداشت
        if (valueInDecimal % 1 == 0 && valueInDecimal > 0)
        {
            return ValidationResult.Success;
        }

        if (ConstantKeys.CurrentSystemCurrencyHasDecimal)
        {
            // 1.2300
            var decimalInString = valueInDecimal.ToString(CultureInfo.InvariantCulture);

            // 23000
            var decimalPart = decimalInString.Split('.').Last();

            // برای مثال مقدار پارامتر ورودی 2 است و تعداد اعشار مقدار وارد شده توسط
            // کاربر هم 2 رقم باشد وارد این ایف نمیشود
            if (decimalPart.Length > ConstantKeys.CurrentSystemCurrencyDecimalCount)
            {
                return new ValidationResult(ErrorMessage ?? $"Decimal length must be equal or less than {ConstantKeys.CurrentSystemCurrencyDecimalCount}");
            }
        }

        return ValidationResult.Success;
    }
}