using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.Menu;

[Table("tblMenuTranslate")]
public class clsMenuTranslate:clsBaseEntity
{
    [ForeignKey("Menu")]
    public Guid MenuId { get; set; }
    public clsMenu Menu { get; set; }
    public string Name { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}