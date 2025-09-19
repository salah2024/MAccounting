namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetAllSellPricesProductModelReceipt;



public class ResultGetAllSellPricesProductModelReceiptDto
{
    public Guid Id { get; set; }
    public Guid? ObjId { get; set; }
    public string RangesSellPriceName { get; set; }
    public decimal Price { get; set; }
    public string CurrencyTypeName { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsNode { get; set; }
}
public class GetAllParentSellPricesProductModelReceiptDto
{
    public Guid? ParentId { get; set; }
}