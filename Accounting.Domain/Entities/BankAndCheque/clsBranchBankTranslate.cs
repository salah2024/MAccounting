using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.BankAndCheque;

[Table("tblBranchBankTranslate")]
public class clsBranchBankTranslate:clsBaseEntity
{
    [ForeignKey("BranchBank")]
    public Guid BranchBankId { get; set; }
    public clsBranchBank BranchBank { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }

}