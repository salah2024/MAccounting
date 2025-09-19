using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorsInDictionary;

/// <summary>
/// درخواست برای گرفتن ویزیتورها
/// </summary>
public class RequestGetVisitorsInDictionaryDto
{
    /// <summary>
    /// متن جستجو
    /// </summary>
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Term { get; set; }
}
