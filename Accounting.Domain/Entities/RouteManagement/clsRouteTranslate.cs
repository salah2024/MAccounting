using Accounting.Domain.Entities.BaseInfo;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.RouteManagement;

[Table("tblRouteTranslate", Schema = "dbo")]
public class clsRouteTranslate:clsBaseEntity
{
    public Guid RouteId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
    public clsRoute Route { get; set; }
}