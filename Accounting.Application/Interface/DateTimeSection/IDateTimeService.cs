namespace Accounting.Application.Interface.DateTimeSection;

/// <summary>
/// سرویس مربوط به تاریخ و ساعت
/// </summary>
public interface IDateTimeService
{
    /// <summary>
    /// گرفتن زمان حال حاضر
    /// برای اینکه در طول یک درخواست یک ساعت مشخص داشته باشیم از این سرویس استفاده میکنیم
    /// </summary>
    /// <returns></returns>
    DateTime GetDateTimeNow();

    /// <summary>
    /// گرفتن سال یک تاریخ
    /// یک تاریخ میگیرد و بسته به آنکه تقویم پیشفرض سیستم چه تقویمی است عدد سال آن تاریخ را برگشت میدهد
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    int GetDateTimeYear(DateTime dateTime);

    /// <summary>
    /// گرفتن تعداد روز یک ماه
    /// </summary>
    /// <param name="year"></param>
    /// <param name="month"></param>
    /// <returns></returns>
    int GetMonthDays(int year, int month);

    /// <summary>
    /// گرفتن تعداد روزهای ماه جاری
    /// بر اساس تاریخ جاری
    /// </summary>
    /// <returns></returns>
    byte GetCurrentMonthDays();
    /// <summary>
    /// گرفتن شماره ماه جاری
    /// مثلا تیر = 4
    /// </summary>
    /// <returns></returns>
    byte GetCurrentMonthNumber();


    /// <summary>
    /// گرفتن روز شروع ماه جاری
    /// </summary>
    /// <returns></returns>
    byte StartDayOfMonth();

    /// <summary>
    /// تاریخ شروع ماه جاری
    /// </summary>
    /// <returns></returns>
    DateTime GetStartOfCurrentMonthDateTime();

    /// <summary>
    /// تاریخ اولین روز هفته جاری
    /// </summary>
    /// <returns></returns>
    DateTime GetStartOfCurrentWeek();

    /// <summary>
    /// گرفتن عنوان روز های گذشته
    /// </summary>
    /// <param name="previousDaysCount"></param>
    /// <returns></returns>
    List<string> GetPreviousDayNames(byte previousDaysCount);
}