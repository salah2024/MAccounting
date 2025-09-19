namespace Accounting.Application.Services.UserSection.SendDebtSmsLog.Queries.GetSendDebtSmsLog;

/// <summary>
/// خروجی صفحه نمایش پیامک های بدهی ارسالی به مشتریان
/// </summary>
public class ResultGetSendDebtSmsLogDto
{
    /// <summary>
    /// لیست پیامک های ارسالی
    /// </summary>
    public List<ResultUserInfoForGetSendDebtSmsLogDto> Users { get; set; } = null!;

    /// <summary>
    /// تعداد پیامک های بدهی ارسالی امروز
    /// </summary>
    public int SentDebtSmsCountOfToday { get; set; }

    /// <summary>
    /// تعداد پیامک های بدهی ارسالی که به مشتری رسیده اند
    /// </summary>
    public int SentDebtSmsCountOfTodayWithOkStatus { get; set; }

    /// <summary>
    /// تعداد پیامک های بدهی ارسالی که در انتظار تعیین وضعیت هستند
    /// </summary>
    public int SentDebtSmsCountOfTodayWithInQueueStatus { get; set; }

    /// <summary>
    /// تعداد پیامک های بدهی ارسالی که به مشتری نرسیده اند
    /// </summary>
    public int SentDebtSmsCountOfTodayWithNOkStatus { get; set; }

    /// <summary>
    /// تعداد پیامک های ارسال شماره حساب که به مشتری رسیده اند
    /// </summary>
    public int SentAccountNumberSmsCountOfTodayWithOkStatus { get; set; }

    /// <summary>
    /// تعداد پیامک های ارسال شماره حساب که در انتظار تعیین وضعیت هستند
    /// </summary>
    public int SentAccountNumberSmsCountOfTodayWithInQueueStatus { get; set; }

    /// <summary>
    /// تعداد پیامک های ارسال شماره حساب که به مشتری نرسیده اند
    /// </summary>
    public int SentAccountNumberSmsCountOfTodayWithNOkStatus { get; set; }
}

/// <summary>
/// آیتم های گرید صفحه نمایش پیامک های بدهی ارسالی به مشتریان
/// </summary>
public class ResultUserInfoForGetSendDebtSmsLogDto
{
    /// <summary>
    /// نام کامل
    /// </summary>
    public string FullName { get; set; } = null!;

    /// <summary>
    /// شماره تلفن
    /// </summary>
    public string PhoneNumber { get; set; } = null!;

    /// <summary>
    /// تعداد پیامک های ارسالی
    /// </summary>
    public int SentDebtSmsCount { get; set; }

    /// <summary>
    /// تاریخ آخرین پیامک ارسالی
    /// </summary>
    public string LastSentSmsDateTime { get; set; } = null!;
}