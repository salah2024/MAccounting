using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblBranchBank")]
public class clsBranchBank:clsBaseEntity
{
    public string BranchName { get; set; }
    [ForeignKey("Bank")]
    public Guid BankId { get; set; }
    public clsBank Bank { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string Code { get; set; }
    public virtual ICollection<clsBankAccount> BankAccounts { get; set; }
    public ICollection<clsBranchBankTranslate> BranchBankTranslates { get; set; }
}