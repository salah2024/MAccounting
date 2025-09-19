namespace Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

/// <summary>
/// خروجی نمایش برند ها در صفحه نمایش لیست محصولات
/// </summary>
public class ResultGetBrandForShowInProductListDto
{
    /// <summary>
    /// آیدی
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// عنوان
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// عکس
    /// </summary>
    public string Image { get; set; } = null!;
}