using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.StoreHouse;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.SellFactor
{
    [Table("tblProductModelSellFactorValues")]
    public class clsProductModelSellFactorValues : clsBaseEntity
    {
        [ForeignKey("ProductModelSellFactor")]
        public Guid ProductModelSellFactorId { get; set; }
        public clsProductModelSellFactor ProductModelSellFactor { get;set;}
        public long Count { get; set; }
        [ForeignKey("Storehouse")]
        public Guid StorehouseId { get; set; }
        public clsStorehouse Storehouse { get; set; }
        public DateTime ProductionDate { get; set; }
        public DateTime ExpireDate { get; set; }
    }
}
