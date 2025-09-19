using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.Identity;

[Table("tblRoleTranslate", Schema = "dbo")]
public class clsRoleTranslate:clsBaseEntity
{

    [ForeignKey("Task")]
    public Guid RoleId { get; set; }
    public clsRole Role { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}