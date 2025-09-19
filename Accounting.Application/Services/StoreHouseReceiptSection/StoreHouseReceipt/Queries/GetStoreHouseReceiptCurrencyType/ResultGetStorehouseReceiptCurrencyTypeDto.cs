namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;



public class ResultGetStorehouseReceiptCurrencyTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ShowName { get; set; }
    public bool Selected { get; set; }
    public int Order { get; set; }
}