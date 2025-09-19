namespace Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

/// <summary>
/// درخواست برای گرفتن محصولات
/// </summary>
public class RequestGetProductModelsDto
{
    /// <summary>
    /// شماره صفحه
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// آیا سایر اطلاعات لود شوند
    /// </summary>
    public bool LoadOtherData { get; set; }

    /// <summary>
    /// محصولات چه برندی نمایش داده شوند
    /// </summary>
    public Guid? BrandId { get; set; }

    /// <summary>
    /// عنوان محصول
    /// </summary>
    public string? ProductTitle { get; set; }

    /// <summary>
    /// محصولات چه دسته بندی نمایش داده شوند
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// محصولات چه صنفی نمایش داده شوند
    /// </summary>
    public Guid? GuildId { get; set; }

    /// <summary>
    /// فقط محصولات موجود نمایش داده شود 
    /// </summary>
    public bool OnlyInStockProducts { get; set; }

    /// <summary>
    /// آیدی مغازه
    /// </summary>
    public Guid? CustomerPlaceInfoId { get; set; }

    public Guid? UserLanguageId { get; set; }

    public bool FromIraq { get; set; }
}