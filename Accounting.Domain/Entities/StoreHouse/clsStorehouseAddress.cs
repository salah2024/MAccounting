using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.RouteManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouse;

[Table("tblStorehouseAddress")]
public class clsStorehouseAddress:clsBaseEntity
{
    [ForeignKey("Storehouse")]
    public Guid StorehouseId { get; set; }
    public clsStorehouse Storehouse { get; set; }
    [ForeignKey("Route")]
    public Guid RouteId { get; set; }
    public clsRoute Route { get; set; }
    public string Tel { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lang { get; set; }
    [Column(TypeName = "decimal(18, 15)")]
    public decimal Lat { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
}