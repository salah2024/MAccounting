using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Forms;

public class UpdateBankFrm
{
    [Required]
    public Guid BankId { get; set; }
    [Required]
    public string BankName { get; set; }
    [Required]
    public string Address { get; set; }
    public string Description { get; set; }
}