using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.Cost
{
    [Table("tblCostCenterItems")]
    public class clsCostCenterItems:clsBaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        //[ForeignKey("clsCostCenter")]
        //public Guid CostCenterId { get; set; }
        //public virtual clsCostCenter CostCenter { get; set; }
        //public ICollection<clsDocumentDetailsCostCenterItems> DocumentDetailsCostCenterItems { get; set; }
    }
}
