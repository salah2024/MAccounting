namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Forms;

public class NewDocumentDetailsFrm
{
    public Guid DocumentId { get; set; }
    public Guid AccountingHeadId { get; set; }
    public Guid? UserInfoId { get; set; }
    public decimal DebtorAmount { get; set; }
    public decimal CreditorAmount { get; set; }
    public string? Description { get; set; }
    public Guid? OtherCurrencyTypeId { get; set; }
    public List<CostCenterItemDto> lstCostCenterItem { get; set; }
    public List<DocumentDetailsChequePaperReceivedDto>? lstDocumentDetailsChequePaperReceived { get; set; }
    public List<DocumentDetailsChequePaperPaiedDto>? lstDocumentDetailsChequePaperPaied { get; set; }

    //public List<FilesDto> lstFiles { get; set; }
    //public List<IFormFile> Files { get; set; }
}

public class DocumentDetailsChequePaperPaiedDto
{
    public Guid ChequePaperId { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }//تاریخ صدور
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public bool IsChequeOfDay { get; set; }
}

public class DocumentDetailsChequePaperReceivedDto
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


//public  class FilesDto
//{
//    public IFormFile File { get; set; }
//}