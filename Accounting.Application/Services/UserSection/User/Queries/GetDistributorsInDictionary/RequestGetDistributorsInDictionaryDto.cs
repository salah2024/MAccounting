using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Queries.GetDistributorsInDictionary;

/// <summary>
/// درخواست برای گرفتن راننده ها
/// </summary>
public class RequestGetDistributorsInDictionaryDto
{
    /// <summary>
    /// متن جستجو
    /// </summary>
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Term { get; set; }
}