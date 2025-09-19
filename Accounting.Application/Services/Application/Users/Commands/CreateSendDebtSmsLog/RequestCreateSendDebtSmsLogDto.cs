using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;

namespace Accounting.Application.Services.Application.Users.Commands.CreateSendDebtSmsLog;

/// <summary>
/// درخواست برای ایجاد لاگ ارسال پیامک بدهی به مشتری
/// </summary>
public class RequestCreateSendDebtSmsLogDto
{
    public Guid UserId { get; set; }

    /// <summary>
    /// قیمت
    /// </summary>
    [MinValue(1)]
    public int Price { get; set; }

    /// <summary>
    /// واحد ریال باشد یا تومان
    /// </summary>
    public bool IsRial { get; set; }

    /// <summary>
    /// تاریخ سر رسید بدهی
    /// </summary>
    [Required]
    [RegularExpression(@"^(13|14)\d{2}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$")]
    public string DebtDueDate { get; set; } = null!;
}