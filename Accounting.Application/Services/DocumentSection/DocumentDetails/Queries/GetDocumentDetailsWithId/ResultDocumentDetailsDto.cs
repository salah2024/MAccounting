using Accounting.Domain.Entities.Document;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;

public class ResultDocumentDetailsDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid? UserInfoId { get; set; }
    public decimal DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public string FilePath { get; set; }
    public string Description { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public clsDocumentDetailsRequiredDetailedValue DocumentDetailsRequiredDetailedValue { get; set; }
    public List<CostCenterItemForDocumentDetailsWithIdDto> lstCostCenterItem { get; set; }
    public List<GetDocumentDetailsChequePaperReceivedDto>? lstDocumentDetailsChequePaperReceived { get; set; }
    public List<GetDocumentDetailsChequePaperPaiedDto>? lstDocumentDetailsChequePaperPaied { get; set; }
}

public class GetDocumentDetailsChequePaperPaiedDto
{
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public bool IsChequeOfDay { get; set; }
}

public class GetDocumentDetailsChequePaperReceivedDto
{
    public string BackNumber { get; set; }
    public decimal Value { get; set; }
    public string SerialNumber { get; set; }
    public Guid UserId { get; set; }
    public string OwnerCheque { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }
    public string? Description { get; set; }
}
