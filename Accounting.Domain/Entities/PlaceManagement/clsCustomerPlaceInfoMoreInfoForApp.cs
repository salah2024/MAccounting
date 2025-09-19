using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PlaceManagement;

[Table("tblCustomerPlaceInfoMoreInfoForApp")]
public class clsCustomerPlaceInfoMoreInfoForApp : clsBaseEntity
{
    [ForeignKey(nameof(clsCustomerPlaceInfo))]
    public Guid CustomerPlaceInfoId { get; set; }
    public Guid CityId { get; set; }
    public Guid AreaId { get; set; }
    public bool IsLegalCustomer { get; set; }
    public string? Keywords { get; set; }
    public bool? IsAnyPhoto { get; set; }
    public bool? IsAnyVideo { get; set; }
    public int? PersonnelCount { get; set; }
    public string? LstAllSocialMediaTypeIds { get; set; }
    public double? MaxOrderSize { get; set; }
    public string? AreaTitle { get; set; }
    public string? RouteTitle { get; set; }
    public string? GuildTitle { get; set; }
    public string? ClassTitle { get; set; }
    public string? OwnerShipTitle { get; set; }
    public clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }

}