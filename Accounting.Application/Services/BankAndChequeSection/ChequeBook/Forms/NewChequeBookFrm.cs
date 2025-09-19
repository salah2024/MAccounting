using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Forms;

public class NewChequeBookFrm
{
    [Required]
    public DateTime ProductDate { get; set; }
    [Required]
    public string StartSerial { get; set; }
    [Required]
    public int PaperCount { get; set; }
    [Required]
    public string Seri { get; set; }
    [Required]
    public Guid ChequeTypeId { get; set; }
    [Required]
    public Guid BankAccountId { get; set; }
}