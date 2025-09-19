using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.UserManager;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.RouteManagement;

[Table("tblRoute")]
public class clsRoute:clsBaseEntity
{
    [DefaultValue(0)]
    public long Order { get; set; }
    [ForeignKey("clsRoute")]
    public Guid? AreaId { get; set; }
    public string Name { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lang { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lat { get; set; }
    public virtual clsArea Area { get; set; }
    public virtual ICollection<clsCustomerPlaceInfo> CustomerPlaceInfos { get; set; }
    public virtual ICollection<clsVisitorRoute> visitorRoute { get; set; }
    public virtual ICollection<clsReceiveAddress> SellFactor { get; set; }
    public ICollection<clsUserAddress> StoreUserAddress { get; set; }
    public ICollection<clsRouteTranslate> RouteTranslates { get; set; }
}