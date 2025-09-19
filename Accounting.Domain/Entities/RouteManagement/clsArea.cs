using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.UserManager;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.RouteManagement;

[Table("tblArea")]
public class clsArea:clsBaseEntity
{
    [DefaultValue(0)]
    public long Order { get; set; }
    [ForeignKey("clsProvinceCity")]
    public Guid? ProvinceCityId { get; set; }
    [Required]
    public string Name { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lang { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lat { get; set; }
    public virtual clsProvinceCity ProvinceCity { get; set; }
    public virtual ICollection<clsRoute> Routes { get; set; }
    public virtual ICollection<clsVisitorRoute> visitorRoute { get; set; }
    public virtual ICollection<clsReceiveAddress> SellFactor { get; set; }
    public virtual ICollection<clsAreaTranslate> AreaTranslates { get; set; }
}