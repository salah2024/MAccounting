using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.RouteManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor;

[Table("tblReceiveAddress")]
public class clsReceiveAddress:clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }
    [ForeignKey("ProvinceCity")]
    public Guid ProvinceCityId { get; set; }
    public clsProvinceCity ProvinceCity { get; set; }
    [ForeignKey("Area")]
    public Guid AreaId { get; set; }
    public clsArea Area { get; set; }
    [ForeignKey("Route")]
    public Guid RouteId { get; set; }
    public clsRoute Route { get; set; }
    public string Address { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lang { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lat { get; set; }
}