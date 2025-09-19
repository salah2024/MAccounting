using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.Bank.Forms;

public class NewBankFrm
{
    [Required]
    public string BankName { get; set; }

    [Required]
    public string Address { get; set; }
    public string Description { get; set; }
}