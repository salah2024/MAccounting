namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails;



public class ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto
{
    public decimal SumAllDebtorAmount { get; set; }
    public decimal SumAllCreditorAmount { get; set; }
    public decimal Remaining { get; set; }
}