using System.Globalization;

namespace Accounting.Common.Function;

public static class FunctionPublic
{
    public static string[] StringToArray(string joinedKeywords)
    {
            if (string.IsNullOrEmpty(joinedKeywords))
            {
                return Array.Empty<string>(); // برگرداندن یک آرایه خالی در صورت ورودی نامعتبر
            }

            // تبدیل رشته به آرایه و حذف فاصله‌های اضافی در صورت وجود
            return joinedKeywords
                .Split(',') // جدا کردن بر اساس کاما
                .Select(keyword => keyword.Trim()) // حذف فاصله‌های اضافی در صورت وجود
                .Where(keyword => !string.IsNullOrEmpty(keyword)) // حذف مقادیر خالی در صورت وجود
                .ToArray();
        }
    public static string? ConvertToPersianDate(DateTime? dateTime)
    {
            if (dateTime == null)
            {
                return null;
            }

            PersianCalendar persianCalendar = new PersianCalendar();
            int persianYear = persianCalendar.GetYear(dateTime.Value);
            int persianMonth = persianCalendar.GetMonth(dateTime.Value);
            int persianDay = persianCalendar.GetDayOfMonth(dateTime.Value);
            int hour = dateTime.Value.Hour;
            int minute = dateTime.Value.Minute;
            int second = dateTime.Value.Second;

            return $"{persianYear}/{persianMonth:00}/{persianDay:00}@{hour:00}:{minute:00}:{second:00}";
        }
    public static string? ConvertToPersianDateWithOutAt(DateTime? dateTime)
    {
        if (dateTime == null)
        {
            return null;
        }

        PersianCalendar persianCalendar = new PersianCalendar();
        int persianYear = persianCalendar.GetYear(dateTime.Value);
        int persianMonth = persianCalendar.GetMonth(dateTime.Value);
        int persianDay = persianCalendar.GetDayOfMonth(dateTime.Value);
       

        return $"{persianYear}/{persianMonth:00}/{persianDay:00}";
    }

    public static string ConvertToPersianDate(DateTime dateTime)
    {
        var pc = new PersianCalendar();
        var persianDate = $"{pc.GetDayOfMonth(dateTime)} {GetPersianMonthName(pc.GetMonth(dateTime))} {pc.GetYear(dateTime)} ساعت {dateTime:HH:mm}";
        return persianDate;
    }

    static string GetPersianMonthName(int month)
    {
        string[] months =
        [
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        ];
        return months[month - 1];
    }


    public static string ConvertToPersianDateWithEx(this string dateTime)
    {
        var convertedDateTime = DateTime.Parse(dateTime);
        PersianCalendar persianCalendar = new PersianCalendar();
        int persianYear = persianCalendar.GetYear(convertedDateTime);
        int persianMonth = persianCalendar.GetMonth(convertedDateTime);
        int persianDay = persianCalendar.GetDayOfMonth(convertedDateTime);
        return $"{persianYear}/{persianMonth:00}/{persianDay:00}";
    }
    public static string RemoveLeadingZeros(string input)
    {
            return input.TrimStart('0');
        }

}