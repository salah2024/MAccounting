namespace Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;

/// <summary>
/// خروجی جستجو روی محصولات
/// </summary>
public class ResultSearchOnUsersDto
{
    /// <summary>
    /// آیدی کاربر
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// نام کامل کاربر
    /// </summary>
    public string FullName { get; set; } = null!;
}