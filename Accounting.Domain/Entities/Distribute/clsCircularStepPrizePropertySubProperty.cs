using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Distribute;

[Table("tblCircularStepPrizePropertySubProperty")]
public class clsCircularStepPrizePropertySubProperty : clsBaseEntity
{
    [ForeignKey("CircularStepPrize")]
    public Guid CircularStepPrizeId { get; set; }
    public clsCircularStepPrize CircularStepPrize { get; set; }
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public clsPropertySubProperty PropertySubProperty { get; set; }

}
