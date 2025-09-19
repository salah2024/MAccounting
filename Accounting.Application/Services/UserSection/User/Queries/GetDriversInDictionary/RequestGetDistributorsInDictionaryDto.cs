using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Queries.GetDriversInDictionary;

/// <summary>
/// درخواست برای گرفتن پخش کننده ها
/// </summary>
public class RequestGetDriversInDictionaryDto
{
    /// <summary>
    /// متن جستجو
    /// </summary>
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Term { get; set; }
}