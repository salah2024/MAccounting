using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoriesForCombo;

/// <summary>
/// ورودی سرچ و صفحه بندی برای بارگذاری دسته بندی ها در کمبو باکس
/// </summary>
public class RequestGetAllCategoriesForComboDto
{
    /// <summary>
    /// عنوان دسته بندی برای جستجو
    /// </summary>
    [MinLength(3)]
    [MaxLength(200)]
    public string? Title { get; set; }

    /// <summary>
    /// شماره صفحه
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// اگر این مورد مقدار داشته باشد
    /// باید دسته بندی هایی رو نمایش بدیم که مربوط به این صنف باشند
    /// </summary>
    public Guid? GuildId { get; set; }
}
