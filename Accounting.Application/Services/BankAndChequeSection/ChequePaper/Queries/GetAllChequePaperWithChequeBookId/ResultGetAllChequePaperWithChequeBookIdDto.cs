namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;

public class ResultGetAllChequePaperWithChequeBookIdDto
{
    public Guid ChequePaperId { get; set; }
    public string SerialNumber { get; set; }
    public Guid StatusId { get; set; }
    public string StatusName { get; set; }
    public string ShenaseSayadi { get; set; }
}