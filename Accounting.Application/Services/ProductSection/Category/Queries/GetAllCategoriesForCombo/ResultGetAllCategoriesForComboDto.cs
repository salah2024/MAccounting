namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoriesForCombo;

/// <summary>
/// خروجی نمایش دسته بندی ها در کمبو باکس
/// </summary>
public class ResultGetAllCategoriesForComboDto
{
    /// <summary>
    /// لیست دسته بندی ها
    /// </summary>
    public Dictionary<Guid, string> Categories { get; set; }

    /// <summary>
    /// آیا صفحه آخر لود شده است
    /// </summary>
    public bool IsLastPage { get; set; }
}