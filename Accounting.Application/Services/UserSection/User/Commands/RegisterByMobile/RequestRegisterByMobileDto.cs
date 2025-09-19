using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterByMobile;

/// <summary>
/// درخواست برای ثبت نامه با موبایل
/// </summary>
public class RequestRegisterByMobileDto
{
    [Required]
    [MaxLength(11)]
    [RegularExpression(@"09\d{9}")]
    public string Mobile { get; set; } = null!;
}