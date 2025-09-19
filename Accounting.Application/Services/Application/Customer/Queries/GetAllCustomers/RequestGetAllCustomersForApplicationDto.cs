using System.ComponentModel.DataAnnotations;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomers;

/// <summary>
/// درخواست برای گرفتن تمامی مشتریان برای اپلیکیشن
/// </summary>
public class RequestGetAllCustomersForApplicationDto
{
    /// <summary>
    /// کلمه مورد جستجو
    /// </summary>
    [MaxLength(100)]
    public string? SearchTerm { get; set; }

    /// <summary>
    /// صفحه بندی
    /// </summary>
    public RequestPagination Pagination { get; set; } = null!;

    /// <summary>
    /// مرتب سازی بر اساس بیشترین بدهکاری
    /// </summary>
    public SortBy SortBy { get; set; }
}

public enum SortBy : byte
{
    MostDebt,       // بیشترین بدهی
    MostCredit,     // بیشترین بستانکاری
    LeastDebt,      // کمترین بدهی
    LeastCredit,     // کمترین بستانکاری
    LeastDebtGreaterThanZero, // کمترین بدهی  های بزرگتر از صفر
    LeastCreditGreaterThanZero, // کمترین بستانکاری های بزرگتر از صفر
}