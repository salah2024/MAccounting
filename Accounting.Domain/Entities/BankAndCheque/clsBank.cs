using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblBank")]
public class clsBank:clsBaseEntity
{
    public string BankName { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public virtual ICollection<clsBranchBank> BranchBanks { get; set; }
    public ICollection<clsBankTranslate> BankTranslates { get; set; }
}