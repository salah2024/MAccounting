using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.TabsContent;

[Table("tblTabsContent")]
public class clsTabsContent:clsBaseEntity
{
    [ForeignKey("BaseInfo")]
    public Guid BaseInfoId { get; set; }
    public clsBaseInfo BaseInfo { get; set; }
    [ForeignKey("Category")]
    public Guid CategoryId { get; set; }
    public clsCategory Category { get; set; }
}