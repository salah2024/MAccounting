namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;

public class StorehouseReceiptDocsForUpdateDto
{
    public string DocName { get; set; }
    public decimal DocNum { get; set; }
    public DateTime DocDate { get; set; }
    public string Description { get; set; }
    public Guid DocTypeId { get; set; }
}