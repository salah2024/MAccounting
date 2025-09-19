namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseRecieptDocsMedia;



public class ResultGetAllStoreHouseRecieptDocsMediaDto
{
    public Guid StoreHouseRecieptDocsMediaId { get; set; }
    public Guid StoreHouseRecieptId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }

}