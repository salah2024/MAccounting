using Accounting.Domain.Entities.StoreHouseReceipt;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;

public class ResultGetAllStoreHouseReceiptDto
{
    public string Code { get; set; }
    public decimal? AllPrice { get; set; }
    public decimal? AllPriceWithFactorOff { get; set; }
    public decimal? AllPriceInBaseCurrency { get; set; }
    public decimal? AllPriceWithFactorOffInBaseCurrency { get; set; }
    public long? AllCount { get; set; }
    public Guid StoreHouseReceiptId { get; set; }
    public DateTime StoreHouseReceiptDate { get; set; }
    public string SupplierFactorCode { get; set; }
    public DateTime ReceiptDate { get; set; }
    public string StoreHouseReceiptTypeName { get; set; }
    public string? UserSellerName { get; set; }
    public string StoreHouseReceiptPayingType { get; set; }
    public string FinalPrice { get; set; }
    public string FinalPriceInBaseCurrency { get; set; }
    public string ActiveCurrency { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public string OffOnStoreHouseReceiptTypeName { get; set; }
    public bool? Confirm { get; set; }
    public string CurrencyName { get; set; }
}