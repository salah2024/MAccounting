namespace Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

/// <summary>
/// خروجی صفحه نمایش محصولات
/// </summary>
public class ResultGetProductModelsAndOtherDataForPageDto
{
    /// <summary>
    /// محصولات
    /// </summary>
    public List<ResultGetProductModelsDto> ProductModels { get; set; } = null!;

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
    public List<ResultGetProductModelsDto> CustomerPlaceProductsInInvoiceDraft { get; set; } = null!;
}
