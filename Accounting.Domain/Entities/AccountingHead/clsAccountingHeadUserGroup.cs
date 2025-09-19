using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Domain.Entities.AccountingHead;

[Table("tblAccountingHeadUserGroup")]
public class clsAccountingHeadUserGroup : clsBaseEntity
{
    [ForeignKey("AccountingHead")] 
    public Guid AccountingHeadId { get; set; }
    public clsAccountingHead AccountingHead { get; set; }
    [ForeignKey("UserGroup")] 
    public Guid UserGroupId { get; set; }
    public clsUserGroup UserGroup { get; set; }
}