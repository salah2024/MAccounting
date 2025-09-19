namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorForCombo;

/// <summary>
/// خروجی نمایش ویزیتور ها در کمبو باکس
/// </summary>
public class ResultGetAllVisitorForComboDto
{
    /// <summary>
    /// لیست ویزیتور ها
    /// </summary>
    public Dictionary<Guid, string> Visitors { get; set; }

    /// <summary>
    /// آیا صفحه آخر لود شده است
    /// </summary>
    public bool IsLastPage { get; set; }
}