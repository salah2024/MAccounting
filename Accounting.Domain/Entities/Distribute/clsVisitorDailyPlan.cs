using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// موجودیت برنامه های روزانه ویزیتور ها
/// </summary>
[Table("tblVisitorsDailyPlans")]
public class clsVisitorDailyPlan : HistoryBaseEntity
{
    #region Properties

    /// <summary>
    /// این برنامه برای کدام ویزیتور است
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// روز ویزیت
    /// در صورت استفاده از دات نت 8 میتوان از
    /// DateOnly
    /// استفاده کرد
    /// </summary>
    public DateTime VisitDateTime { get; set; }

    /// <summary>
    /// شرح
    /// </summary>
    [MaxLength(1000)]
    public string Description { get; set; }

    /// <summary>
    /// تعداد ویزیت خارج از برنامه
    /// نال = نامحدود
    /// </summary>
    public int? UnplanVisitCount { get; set; }

    #endregion

    #region Relations

    public clsUserInfo Visitor { get; set; }

    public ICollection<clsVisitorCustomerPlaceInfoInDailyPlan> CustomerPlaceInfo { get; set; }

    #endregion
}

[Table("")]
 public class clsVisitorDailyVisitPlanRouteCustomGuildAndCategory : HistoryBaseEntity
 {

 }
