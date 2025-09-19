using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblBankAccount")]
public class clsBankAccount:clsBaseEntity
{
    [ForeignKey("BranchBank")]
    public Guid BranchBankId { get; set; }
    public clsBranchBank BranchBank { get; set; }
    public string AccountNum { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsActive { get; set; }
    [ForeignKey("AccountType")]
    public Guid AccountTypeId { get; set; }
    public clsBaseInfo AccountType { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Benefit { get; set; }
    public virtual ICollection<clsChequeBook> ChequeBooks { get; set; }
}