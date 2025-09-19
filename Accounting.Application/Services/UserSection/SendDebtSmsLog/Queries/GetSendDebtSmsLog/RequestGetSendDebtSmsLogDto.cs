using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.SendDebtSmsLog.Queries.GetSendDebtSmsLog;

/// <summary>
/// درخواست برای صفحه نمایش پیامک های بدهی ارسالی به مشتریان
/// </summary>
public class RequestGetSendDebtSmsLogDto
{
    /// <summary>
    /// متن جستجو شده
    /// </summary>
    [MaxLength(100)]
    public string? SearchTerm { get; set; }

    /// <summary>
    /// شماره صفحه
    /// </summary>
    public int Page { get; set; }
}