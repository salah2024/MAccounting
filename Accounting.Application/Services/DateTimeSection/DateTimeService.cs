using System.Globalization;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DateTimeSection;

/// <summary>
/// سرویس کار با تاریخ و زمان
/// </summary>
public class DateTimeService : IDateTimeService
{
    private readonly DateTime _now = DateTime.Now;

    public DateTime GetDateTimeNow() => _now;

    public int GetDateTimeYear(DateTime dateTime)
    {
        CheckCalendars();
        var calendar = ConstantKeys.DefaultSystemCalendarName;
        // تاریخ شمسی
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            return pc.GetYear(dateTime);
        }
        // تاریخ میلادی
        return dateTime.Year;
    }

    public int GetDateTimeMonth(DateTime dateTime)
    {
        CheckCalendars();
        var calendar = ConstantKeys.DefaultSystemCalendarName;
        // تاریخ شمسی
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            return pc.GetMonth(dateTime);
        }
        // تاریخ میلادی
        return dateTime.Month;
    }

    public int GetMonthDays(int year, int month)
    {
        CheckCalendars();
        var calendar = ConstantKeys.DefaultSystemCalendarName;
        // تاریخ شمسی
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            return pc.GetDaysInMonth(year, month);
        }
        // تاریخ میلادی
        return DateTime.DaysInMonth(year, month);
    }

    public byte GetCurrentMonthDays()
    {
        CheckCalendars();
        var year = _now.Year;
        var month = _now.Month;

        var calendar = ConstantKeys.DefaultSystemCalendarName;
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            return (byte)pc.GetDaysInMonth(year, month);
        }
        // تاریخ میلادی
        return (byte)DateTime.DaysInMonth(year, month);


    }

    public byte GetCurrentMonthNumber()
    {
        CheckCalendars();

        var calendar = ConstantKeys.DefaultSystemCalendarName;
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            return (byte)pc.GetMonth(_now);
        }
        // تاریخ میلادی
        return (byte)_now.Month;
    }

    public byte StartDayOfMonth()
    {
        CheckCalendars();
        var calendar = ConstantKeys.DefaultSystemCalendarName;
        DateTime startMonthDateTime;
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            var year = pc.GetYear(_now);
            var month = pc.GetMonth(_now);
            startMonthDateTime = new DateTime(year, month, 1, new PersianCalendar());
            return (byte)startMonthDateTime.DayOfWeek;
        }

        startMonthDateTime = new DateTime(_now.Year, _now.Month, 1);
        return (byte)startMonthDateTime.DayOfWeek;
    }

    /// <summary>
    /// اگر در داخل دیتابیس، "تقویم پیشفرض" هیچکدام
    /// از تقویم های مد نظر ما نبود خطا برگشت میدهیم
    /// </summary>
    /// <exception cref="Exception"></exception>
    private void CheckCalendars()
    {
        var calendar = ConstantKeys.DefaultSystemCalendarName;
        if (calendar != "Solar calendar"
            && calendar != "Gregorian calendar")
        {
            throw new Exception("Default system calendar is not supported!");
        }
    }

    /// <summary>
    /// 1 شنبه
    /// 2 یکشنبه
    /// 3 دوشنبه
    /// </summary>
    /// <exception cref="Exception"></exception>
    private void CheckStartOfWeek()
    {
        var startOfWeek = ConstantKeys.DefaultSystemStartDayOfWeek;
        if (startOfWeek != "1" && startOfWeek != "2" && startOfWeek != "3")
        {
            throw new Exception("Default system start day of week is not supported!");
        }
    }

    public DateTime GetStartOfCurrentMonthDateTime()
    {
        CheckCalendars();
        var calendar = ConstantKeys.DefaultSystemCalendarName;
        if (calendar == "Solar calendar")
        {
            var pc = new PersianCalendar();
            var year = pc.GetYear(_now);
            var month = pc.GetMonth(_now);
            return new DateTime(year, month, 1, new PersianCalendar());
        }

        return new DateTime(_now.Year, _now.Month, 1);
    }

    public DateTime GetStartOfCurrentWeek()
    {
        CheckStartOfWeek();
        var startOfWeek = ConstantKeys.DefaultSystemStartDayOfWeek switch
        {
            "1" => DayOfWeek.Saturday,
            "2" => DayOfWeek.Sunday,
            _ => DayOfWeek.Monday
        }; ;
        int diff = (7 + (_now.DayOfWeek - startOfWeek)) % 7;
        return _now.AddDays(-1 * diff).Date;
    }

    public List<string> GetPreviousDayNames(byte previousDaysCount)
    {
        // گرفتن تاریخ فعلی به شمسی
        var persianCalendar = new PersianCalendar();
        var today = _now;

        // ایجاد لیستی برای ذخیره تاریخ‌ها
        var previousDays = new List<string>();

        for (int i = 0; i < previousDaysCount; i++)
        {
            var pastDate = today.AddDays(-i);
            var month = persianCalendar.GetMonth(pastDate);
            var day = persianCalendar.GetDayOfMonth(pastDate);

            // تبدیل ماه به نام فارسی
            var monthName = GetPersianMonthName(month);

            // اضافه کردن تاریخ به لیست
            previousDays.Add($"{day} {monthName}");
        }

        // تاریخ ها باید برعکس شوند
        previousDays.Reverse();
        return previousDays;
    }

    // متد برای تبدیل عدد ماه به نام ماه فارسی
    static string GetPersianMonthName(int month)
    {
        var persianMonthNames = new[]
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };
        return persianMonthNames[month - 1];
    }
}