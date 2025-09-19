using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Commission;

/// <summary>
/// موجودیت گرید های پورسانت
/// </summary>
[Table("tblCommissionGrades")]
[Index(nameof(Title), nameof(IsDeleted), IsUnique = true)]
public class clsCommissionGrade : clsBaseEntity
{
    /// <summary>
    /// عنوان گرید
    /// A+
    /// B
    /// C
    /// D
    /// </summary>
    [Required]
    [MaxLength(10)]
    public string Title { get; set; }
}