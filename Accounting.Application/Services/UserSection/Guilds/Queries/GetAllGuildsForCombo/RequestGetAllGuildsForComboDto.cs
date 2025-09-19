using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCombo;

/// <summary>
/// ورودی سرچ و صفحه بندی برای بارگذاری صنف ها در کمبو باکس
/// </summary>
public class RequestGetAllGuildsForComboDto
{
    /// <summary>
    /// عنوان صنف برای جستجو
    /// </summary>
    [MinLength(3)]
    [MaxLength(200)]
    public string? Title { get; set; }

    /// <summary>
    /// شماره صفحه
    /// </summary>
    public int PageNumber { get; set; }

    public Guid? CategoryId { get; set; }
}
