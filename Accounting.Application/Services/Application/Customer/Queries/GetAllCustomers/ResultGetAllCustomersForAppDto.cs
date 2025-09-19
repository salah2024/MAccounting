using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomers;

/// <summary>
/// خروجی گرفتن تمامی مشتریان برای اپلیکیشن
/// </summary>
public class ResultGetAllCustomersForAppDto
{
    /// <summary>
    /// نام کامل
    /// </summary>
    public string FullName { get; set; } = null!;

    /// <summary>
    /// شماره موبایل
    /// </summary>
    public string PhoneNumber { get; set; } = null!;

    /// <summary>
    /// اختلاف بین بدهکاری و بستانکاری
    /// </summary>
    public decimal CreditBalance { get; set; }

    /// <summary>
    /// وضعیت کلی حساب
    /// بدهکار یا بستانکار یا بالانس
    /// </summary>
    public BalanceStatus BalanceStatus { get; set; }
}