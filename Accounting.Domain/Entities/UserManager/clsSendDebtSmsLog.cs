using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Domain.Entities.UserManager;

/// <summary>
/// پیامک های بدهی که به مشتریان ارسال میشود
/// </summary>
[Table("tblSendDebtSmsLog")]
public class clsSendDebtSmsLog : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی کاربر
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// متن پیامک ارسالی
    /// </summary>
    [Required]
    [MaxLength(1000)]
    public string SmsBody { get; set; } = null!;

    #endregion

    #region Relations

    public clsUserInfo User { get; set; } = null!;

    /// <summary>
    /// آیدی پیامک دریافتی از کاوه نگار
    /// </summary>
    public long MessageIdFromKaveNegar { get; set; }

    public KaveNegarSmsStatus DebtSmsStatus { get; set; }

    public KaveNegarSmsStatus AccountNumberSmsStatus { get; set; }

    #endregion
}

/// <summary>
/// وضعیت پیامک کاوه نگار
/// </summary>
public enum KaveNegarSmsStatus
{
    None = 0,             // بدون وضعیت پیامک هنوز ارسال نشده است
    InQueue = 1,          // در صف ارسال قرار دارد
    Scheduled = 2,        // زمان بندی شده (ارسال در تاریخ معین)
    SentToOperator = 4,   // ارسال شده به مخابرات
    SentToOperatorAlt = 5,// ارسال شده به مخابرات (همانند وضعیت 4)
    Failed = 6,           // خطا در ارسال پیام (Failed)
    Delivered = 10,       // رسیده به گیرنده (Delivered)
    Undelivered = 11,     // نرسیده به گیرنده (Undelivered)
    Cancelled = 13,       // ارسال پیام لغو شده (Cancelled)
    Blocked = 14,         // بلاک شده است (Blocked)
    InvalidId = 100       // وضعیت نامشخص
}