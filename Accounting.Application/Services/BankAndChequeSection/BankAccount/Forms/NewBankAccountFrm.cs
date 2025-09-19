using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;

public class NewBankAccountFrm
{
    [Required]
    public Guid BranchBankId{ get; set; }
    [Required]
    public string AccountNumber{ get; set; }
    [Required]
    public DateTime StartDate{ get; set; }

    [Required]
    public Guid AccountTypeId { get; set; }

    public decimal Benefit { get; set; } = 0;

}