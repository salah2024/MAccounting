namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;



public class ResultGetAllStatusChequeForUpdateChequePaperDto
{
    public Guid StatusId { get; set; }
    public string StatusName { get; set; }
    public string StatusDescription { get; set; }
}