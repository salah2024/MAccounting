namespace Accounting.Application.Services.Application.Users.Queries.GetUserDebtSmsLog;

/// <summary>
/// کاربر در گرید صفحه ارسال پیامک بدهی به مشتریان
/// </summary>
public class UserDataInGetUserDebSmsLogDto
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;
}