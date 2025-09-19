using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.UserManager;

/// <summary>
/// ثبت نام با موبایل
/// ابتدا در این جدول کارهای مربوط به ثبت نام را انجام میدهیم
/// و بعد از اینکه کد تایید وارد شد در جدول کاربران
/// کاربر جدید را اضافه میکنیم
/// </summary>
[Table("tblRegistrationByMobile")]
[Index(nameof(Mobile), IsUnique = true)]
public class clsRegistrationByMobile : clsBaseEntity
{
    /// <summary>
    /// شماره موبایل
    /// </summary>
    [Required]
    [MaxLength(11)]
    public string Mobile { get; set; }

    /// <summary>
    /// کد فعال سازی
    /// </summary>
    [Required]
    [MaxLength(6)]
    public string ActivationCode { get; set; }

    /// <summary>
    /// زمان ارسال کد به ساعت جهانی
    /// </summary>
    public DateTime CodeSendAtUtc { get; set; }

    /// <summary>
    /// تعداد دفعاتی که کد فعال سازی را اشتباه وارد کرده است
    /// </summary>
    public byte FailedAttemptsCount { get; set; }

    /// <summary>
    /// توکن رندوم
    /// </summary>
    public Guid RandomToken { get; set; }
}