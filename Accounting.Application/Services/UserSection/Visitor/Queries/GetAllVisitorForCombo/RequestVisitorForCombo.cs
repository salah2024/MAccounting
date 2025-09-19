using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorForCombo;

/// <summary>
/// ورودی سرچ و صفحه بندی برای بارگذاری ویزیتور ها در کمبو باکس
/// </summary>
public class RequestVisitorForCombo
{
    /// <summary>
    /// نام و نام خانوادگی ویزیتور برای جستجو
    /// </summary>
    [MinLength(3)]
    [MaxLength(200)]
    public string? FullName { get; set; }

    /// <summary>
    /// شماره صفحه
    /// </summary>
    public int PageNumber { get; set; }
}
