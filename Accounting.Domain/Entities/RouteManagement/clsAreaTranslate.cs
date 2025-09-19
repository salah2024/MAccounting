using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.RouteManagement;

[Table("tblAreaTranslate", Schema = "dbo")]
public class clsAreaTranslate:clsBaseEntity
{
    public Guid AreaId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
    public clsArea Area { get; set; }
}