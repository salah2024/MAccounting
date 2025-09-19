using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouse;

[Table("tblStorehouseTranslate")]
public class clsStorehouseTranslate:clsBaseEntity
{
    [ForeignKey("Storehouse")]
    public Guid StorehouseId { get; set; }
    public clsStorehouse Storehouse { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}