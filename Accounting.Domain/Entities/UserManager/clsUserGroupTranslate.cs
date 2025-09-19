using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserGroupTranslate")]
public class clsUserGroupTranslate:clsBaseEntity
{
    [ForeignKey("UserGroup")]
    public Guid UserGroupId { get; set; }
    public clsUserGroup UserGroup { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}