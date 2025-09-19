namespace Accounting.Application.Dtos;

/// <summary>
/// لود کردن تمامی اصناف و دسته بندی ها
/// </summary>
public class GetDataForLoadCategoriesAndGuildsDto
{
    public Dictionary<Guid, string> Guilds { get; set; }
}