using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.RouteManagement;

[Table("tblProvinceCityTranslate", Schema = "dbo")]
public class clsProvinceCityTranslate:clsBaseEntity
{
    public Guid ProvinceCityId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
    public clsProvinceCity ProvinceCity { get; set; }
}