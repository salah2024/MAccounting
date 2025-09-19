using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.BaseInfo;

/// <summary>
/// رکورد هایی که تاریخ پایان آنها بزرگتر از تاریخ پایان سال مال جاری میباشند
/// </summary>
[Table("tblOutOfFinancialYear")]
public class clsOutOfFinancialYear : clsBaseEntity
{
    [Required]
    [MaxLength(100)]
    public string TableName { get; set; }

    public Guid IdValue { get; set; }
}