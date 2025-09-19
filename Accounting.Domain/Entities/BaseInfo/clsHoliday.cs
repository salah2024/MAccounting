using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.BaseInfo;

/// <summary>
/// روز های تعطیلی
/// </summary>
[Table("tblHolidays")]
public class clsHoliday : clsBaseEntity
{
    /// <summary>
    /// سال
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// ماه
    /// </summary>
    public byte Month { get; set; }

    /// <summary>
    /// روز
    /// </summary>
    public byte Day { get; set; }
}