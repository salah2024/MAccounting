namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCombo;

/// <summary>
/// خروجی نمایش صنف ها در کمبو باکس
/// </summary>
public class ResultGetAllGuildsForComboDto
{
    /// <summary>
    /// لیست صنف ها
    /// </summary>
    public Dictionary<Guid, string> Guilds { get; set; }

    /// <summary>
    /// آیا صفحه آخر لود شده است
    /// </summary>
    public bool IsLastPage { get; set; }
}