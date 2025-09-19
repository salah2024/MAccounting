namespace Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;

/// <summary>
/// خروجی افزودن شماره تلفن برای کاربر توسط ویزیتور
/// </summary>
public class ResultAddPhoneNumberToUserDto
{
    /// <summary>
    /// آیدی مشتری
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// شماره تلفن
    /// </summary>
    public string PhoneNumber { get; set; } = null!;
}