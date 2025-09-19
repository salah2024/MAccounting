using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;

public class UpdateBankAccountFrm
{
    [Required]
    public Guid BankAccountId { get; set; }
    [Required]
    public Guid BranchBankId { get; set; }
    [Required]
    public string AccountNumber { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public Guid AccountTypeId { get; set; }

    public decimal Benefit { get; set; } = 0;

}