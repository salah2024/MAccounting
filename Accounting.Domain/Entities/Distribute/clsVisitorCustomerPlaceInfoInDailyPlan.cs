using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// مغازه هایی که ویزیتور باید در ویزیت روزانه آنها را ویزیت کند
/// </summary>
[Table("tblVisitorCustomerPlaceInfoInDailyPlans")]
public class clsVisitorCustomerPlaceInfoInDailyPlan : HistoryBaseEntity
{
    #region Properties

    /// <summary>
    /// این مغازه برای کدام برنامه روزانه است
    /// </summary>
    public Guid VisitorDailyPlanId { get; set; }

    /// <summary>
    /// مغازه ایی که ویزیتور باید آن را ویزیت کند
    /// </summary>
    public Guid CustomerPlaceInfoId { get; set; }

    #endregion

    #region Relations

    public clsVisitorDailyPlan VisitorDailyPlan { get; set; }

    public clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }

    #endregion
}