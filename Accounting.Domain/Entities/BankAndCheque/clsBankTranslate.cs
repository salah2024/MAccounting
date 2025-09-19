using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblBankTranslate")]
public class clsBankTranslate:clsBaseEntity
{
    [ForeignKey("Bank")]
    public Guid BankId { get; set; }
    public clsBank Bank { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }

    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}