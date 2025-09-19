using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// برنامه پایه ویزیتور
/// برنامه روزانه باید در زیر مجموعه این "برنامه پایه" باشد
/// هر ویزیتور یک برنامه پایه دارد
/// </summary>
[Table("tblVisitorBasePlans")]
public class clsVisitorBasePlan : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// سال مالی
    /// </summary>
    public Guid FinancialYearId { get; set; }

    /// <summary>
    /// ویزیتور
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// شرح
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    #endregion

    #region Relations

    public clsFinancialYear FinancialYear { get; set; }

    public clsUserInfo Visitor { get; set; }

    public ICollection<clsVisitorBasePlanRoute> Routes { get; set; } = new List<clsVisitorBasePlanRoute>();

    #endregion
}