using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;

/// خروجی افزودن شماره تلفن برای کاربر توسط ویزیتور
public class RequestAddPhoneNumberToUserDto
{
    /// <summary>
    /// آیدی مشتری
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// شماره تلفن
    /// </summary>
    [Required]
    [RegularExpression(@"09\d{9}")]
    public string PhoneNumber { get; set; } = null!;
}