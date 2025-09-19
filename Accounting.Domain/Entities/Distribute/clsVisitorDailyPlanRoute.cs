using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// موجودیت مسیر های برنامه های روزانه ویزیتور
/// </summary>
[Table("tblVisitorsDailyPlansRoutes")]
 public class clsVisitorDailyPlanRoute : HistoryBaseEntity
 {
    #region Properties

    /// <summary>
    /// آیدی برنامه روزانه ویزیتور
    /// </summary>
    public Guid VisitorDailyVisitPlanId { get; set; }

    /// <summary>
    /// آیدی کشور
    /// </summary>
    public Guid? CountryId { get; set; }

    /// <summary>
    /// آیدی استان
    /// </summary>
    public Guid? ProvinceId { get; set; }

    /// <summary>
    /// آیدی شهرستان
    /// </summary>
    public Guid? CityId { get; set; }

    /// <summary>
    /// آیدی منطقه
    /// </summary>
    public Guid? AreaId { get; set; }

    /// <summary>
    /// آیدی مسیر
    /// </summary>
    public Guid? RouteId { get; set; }

    #endregion

    #region Relations

    public clsVisitorDailyPlan VisitorDailyVisitPlan { get; set; }

    public clsProvinceCity? Country { get; set; }

    public clsProvinceCity? Province { get; set; }

    public clsProvinceCity? City { get; set; }

    public clsArea? Area { get; set; }

    public clsRoute? Route { get; set; }

    #endregion
}
