using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.StoreHouseReceipt
{
    [Table("tblSellPricesProductModelPropertySubProperty")]
    public class clsSellPricesProductModelPropertySubProperty:clsBaseEntity
    {
        [ForeignKey("SellPricesProductModel")]
        public Guid SellPricesProductModelId { get; set; }
        public clsSellPricesProductModelStock SellPricesProductModel { get; set; }
        [ForeignKey("PropertySubProperty")]
        public Guid PropertySubPropertyId { get; set; }
        public clsPropertySubProperty PropertySubProperty { get; set; }
    }
}
