using Accounting.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.Product
{
    [Table("tblProductModelSize")]
    public class clsProductModelSize:clsBaseEntity
    {
        [ForeignKey("ProductModel")]
        public Guid ProductModelId { get; set; }
        public virtual clsProductModelBarCode ProductModel { get; set; }
        public decimal length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
