using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.AccountingHeadRole;

[Table("tblAccountingHeadRolesDate")]
public class clsAccountingHeadRolesDate:clsBaseEntity
{
    [ForeignKey("clsAccountingHeadRoles")]
    public Guid AccountingHeadRoleId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string DaysNum { get; set; }
    public clsAccountingHeadRoles AccountingHeadRoles { get; set; }
}