namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsWithDateForAHSelected;



public class RequestGetAllSumDocumentDetailsWithDateForAHSelectedDto
{
    public Guid AccountingHeadId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}