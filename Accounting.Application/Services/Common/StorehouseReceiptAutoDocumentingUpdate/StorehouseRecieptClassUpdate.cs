using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.StoreHouseReceipt;


namespace Accounting.Application.Services.Common.StorehouseReceiptAutoDocumentingUpdate;

public class StorehouseRecieptClassUpdate
{
    public Guid ID { get; set; }
    public string Code { get; set; }
    public Guid StoreHouseReceiptPayingTypeId { get; set; }
    public clsBaseInfo StoreHouseReceiptPayingType { get; set; }
    public Guid? UserInfoId { get; set; }
    public clsUserInfo? UserInfo { get; set; }
    public bool? IsCarryPriceByOur { get; set; }
    public clsBaseInfo carryPriceType { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal CarryPriceInBaseCurrency { get; set; }
    public decimal OffOnStoreHouseReceipt { get; set; }
    public decimal OffOnStoreHouseReceiptInBaseCurrency { get; set; }
    public Guid OffOnStoreHouseReceiptTypeId { get; set; }
    public clsBaseInfo OffOnStoreHouseReceiptType { get; set; }
    public string OffOnStoreHouseReceiptTypeName { get; set; }
    public clsBaseInfo StoreHouseReceiptType { get; set; }
    public string StoreHouseReceiptTypeName { get; set; }
    public long? DocumentNumber { get; set; }
    public string? NumOfDoc { get; set; }
    public clsStoreHouseReceiptOtherCurrency? OtherCurrency { get;set;}
    public ICollection<clsProductModelStoreHouseReceipt> ProductModelStoreHouseReceipts { get; set; }
    public ICollection<clsAccountingHeadStoreHouseReceipt> AccountingHeadStoreHouseReceipts { get; set; }
    public ICollection<clsStoreHouseReceiptPayingTypeMixed> StoreHouseReceiptPayingTypeMixeds { get; set; }
    public ICollection<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
    public ICollection<clsStoreHouseReceiptOtherCurrency> StoreHouseReceiptOtherCurrencies { get; set; }
    public ICollection<clsStorehouseReceiptChequePaper> StorehouseReceiptChequePapers { get; set; }
}