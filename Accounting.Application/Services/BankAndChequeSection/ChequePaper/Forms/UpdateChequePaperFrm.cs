namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Forms;

public class UpdateChequePaperFrm
{
    public Guid ChequePaperId { get; set; }
    public string SerialNumber { get; set; }
    public Guid StatusId { get; set; }
    public string ShenaseSayadi { get; set; }
}