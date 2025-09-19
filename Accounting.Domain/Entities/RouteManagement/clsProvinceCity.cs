using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Distribute;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.UserManager;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.RouteManagement;

[Table("tblProvinceCity")]
public class clsProvinceCity : clsBaseEntity
{
    [ForeignKey("Parent")]
    public Guid? ParentId { get; set; }
    public clsProvinceCity? Parent { get; set; }
    public string Name { get; set; }
    public string Des { get; set; }
    public int Priority { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal DefaultLang { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal DefaultLat { get; set; }
    public ICollection<clsProvinceCity> Children { get; set; }
    public virtual ICollection<clsArea> Areas { get; set; }
    public virtual ICollection<clsVisitorBasePlanRoute> VisitorBasePlanDetailsCountry { get; set; }
    public virtual ICollection<clsVisitorBasePlanRoute> VisitorBasePlanDetailsProvince { get; set; }
    public virtual ICollection<clsVisitorBasePlanRoute> VisitorBasePlanDetailsCity { get; set; }
    public virtual ICollection<clsUserInfo> UserInfos { get; set; }
    public virtual ICollection<clsVisitorRoute> visitorRoute { get; set; }
    public virtual ICollection<clsReceiveAddress> SellFactor { get; set; }
    public virtual ICollection<clsProvinceCityTranslate> ProvinceCityTranslates { get; set; }
}