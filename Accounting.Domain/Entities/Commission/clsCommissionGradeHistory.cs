using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums;

namespace Accounting.Domain.Entities.Commission;

/// <summary>
/// موجودیت سابقه گرید های پورسانت
/// </summary>
[Table("tblCommissionGradeHistories")]
public class clsCommissionGradeHistory : HistoryBaseEntity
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

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public HistoryOperationType OperationType { get; set; }
}