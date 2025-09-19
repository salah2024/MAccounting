using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;

public class UpdateBranchBankFrm
{
    [Required]
    public Guid BranchBankId { get; set; }
    [Required]
    public Guid BankId { get; set; }
    [Required]
    public string BranchName { get; set; }
    public string Address { get; set; }
    public string Tel { get; set; }
    public string Code { get; set; }
}