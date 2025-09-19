using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// مسیر های برنامه پایه ویزیتور
/// زمان های این رکورد ها باید در بازه زمانی جدول پرنت یعنی
/// clsVisitorBasePlan
/// باشند
/// </summary>
[Table("tblVisitorBasePlanRoutes")]
public class clsVisitorBasePlanRoute : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// کشور
    /// </summary>
    public Guid? CountryId { get; set; }

    /// <summary>
    /// استان
    /// </summary>
    public Guid? ProvinceId { get; set; }

    /// <summary>
    /// شهرستان
    /// </summary>
    public Guid? CityId { get; set; }

    /// <summary>
    /// منطقه
    /// </summary>
    public Guid? AreaId { get; set; }

    /// <summary>
    /// مسیر
    /// </summary>
    public Guid? RouteId { get; set; }

    /// <summary>
    /// آیا فعال است
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// برنامه پایه ویزیتور
    /// </summary>
    public Guid VisitorBasePlanId { get; set; }

    #endregion

    #region Relations

    public clsProvinceCity? Country { get; set; }

    public clsProvinceCity? Province { get; set; }

    public clsProvinceCity? City { get; set; }

    public clsArea? Area { get; set; }

    public clsRoute? Route { get; set; }

    public clsVisitorBasePlan VisitorBasePlan { get; set; }

    public ICollection<clsVisitorBasePlanRouteCustomGuildAndCategory> CustomGuildsAndCategories { get; set; }

    #endregion
}