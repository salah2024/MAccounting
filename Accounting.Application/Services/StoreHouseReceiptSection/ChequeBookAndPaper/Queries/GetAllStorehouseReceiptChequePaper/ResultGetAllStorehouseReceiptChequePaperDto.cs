namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllStorehouseReceiptChequePaper;



public class ResultGetAllStorehouseReceiptChequePaperDto
{
    public Guid Id { get; set; }
    public string SerialNumber { get; set; }
    public string ShenaseSayadi { get; set; }
    public decimal Value { get; set; }
    public DateTime IssuanceDate { get; set; }
    public DateTime DueDate { get; set; }//تاریخ سررسید
    public bool IsChequeOfDay { get; set; }
}