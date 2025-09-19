using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;

public class NewBranchBankFrm
{
    [Required]
    public string BranchName { get; set; }
    [Required]
    public Guid BankId { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string Code { get; set; }
}