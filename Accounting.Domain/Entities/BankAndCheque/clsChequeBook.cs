using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblChequeBook")]
public class clsChequeBook:clsBaseEntity
{
    public DateTime ProductDate { get; set; }
    public string StartSerial { get; set; }
    public int PaperCount { get; set; }
    public string Seri { get; set; }
    [ForeignKey("ChequeType")]
    public Guid ChequeTypeId { get; set; }
    public clsBaseInfo ChequeType { get; set; }
    [ForeignKey("BankAccount")]
    public Guid BankAccountId { get; set; }
    public clsBankAccount BankAccount { get; set; }
    public virtual ICollection<clsChequePaper> ChequePapers { get; set; }
}