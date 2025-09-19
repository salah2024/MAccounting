using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Domain.Entities.AccountingHeadRole;

[Table("tblAccountingHeadRoles")]
public class clsAccountingHeadRoles:clsBaseEntity
{
    [ForeignKey("clsRole")]
    public Guid RoleId { get; set; }
    public clsRole Role { get; set; }

    [ForeignKey("clsAccountingHead")]
    public Guid AccountingHeadId { get; set; }
    public clsAccountingHead AccountingHead { get; set; }
    public ICollection<clsAccountingHeadRolesDate> AccountingHeadRolesDates { get; set; }
}