using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

namespace Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetIraqProductModels;

/// <summary>
/// خروجی صفحه نمایش محصولات عراق
/// </summary>
public class ResultGetIraqProductModelsAndOtherDataForPageDto
{
    /// <summary>
    /// محصولات
    /// </summary>
    public List<ResultGetIraqProductModelsDto> ProductModels { get; set; } = null!;

    /// <summary>
    /// برند ها
    /// </summary>
    public List<ResultGetBrandForShowInProductListDto> Brands { get; set; } = null!;

    /// <summary>
    /// صنف های کاربر داخل سیستم
    /// </summary>
    public Dictionary<Guid, string> Guilds { get; set; } = null!;

    /// <summary>
    /// دسته بندی ها
    /// </summary>
    public Dictionary<Guid, string> Categories { get; set; } = null!;

    /// <summary>
    /// نام صاحب مغازه
    /// </summary>
    public string? CustomerPlaceOwner { get; set; }

    /// <summary>
    /// عنوان مغازه
    /// </summary>
    public string? CustomerPlaceTitle { get; set; }

    /// <summary>
    /// محصولاتی که داخل پیش فاکتور مغازه انتخابی هستند
    /// </summary>
    public List<ResultGetIraqProductModelsDto> CustomerPlaceProductsInInvoiceDraft { get; set; } = null!;

    public string CompanyCode { get; set; } = null!;
}