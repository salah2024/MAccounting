using DbLogger.Core.Migrations;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Accounting.Common.Attributes;

/// <summary>
/// بررسی صحت تاریخ شمسی
/// آیا تاریخ شمسی به درستی وارد شده است
/// اگر 31 آبان را وارد کرد باید خطا برگشت دهیم
/// </summary>
public class ValidPersianDateTimeAccuracyAttribute : ValidationAttribute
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

        const string errorMessage = "Persian calendar value is not correct!";
        const string pattern = @"^\d{4}/\d{1,2}/\d{1,2}$";
        var persianDateTimeInString = value.ToString();
        if (!Regex.IsMatch(persianDateTimeInString, pattern))
        {
            return new ValidationResult(errorMessage);
        }
        var splitPersianDateTime = persianDateTimeInString.Split('/');
        var year = int.Parse(splitPersianDateTime[0]);
        var month = int.Parse(splitPersianDateTime[1]);
        var day = int.Parse(splitPersianDateTime[2]);
        var persianCalendar = new PersianCalendar();
        try
        {
            _ = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
        }
        catch (ArgumentOutOfRangeException e)
        {
            return new ValidationResult(errorMessage);
        }
        return ValidationResult.Success;
    }
}