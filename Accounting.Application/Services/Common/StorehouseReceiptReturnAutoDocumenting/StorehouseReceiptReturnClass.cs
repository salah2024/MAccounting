using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.StoreHouseReceipt;

namespace Accounting.Application.Services.Common.StorehouseReceiptReturnAutoDocumenting;

public class StorehouseReceiptReturnClass
{
    public Guid ID { get; set; }
    public string Code { get; set; }
    public Guid StorehouseReceiptPayingTypeId { get; set; }
    public clsBaseInfo StorehouseReceiptPayingType { get; set; }
    public Guid? UserInfoId { get; set; }
    public clsUserInfo? UserInfo { get; set; }
    public bool? IsCarryPriceByOur { get; set; }
    public Guid? CarryPriceTypeId { get; set; }
    public clsBaseInfo carryPriceType { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal OffOnStorehouseReceipt { get; set; }
    public Guid OffOnStorehouseReceiptTypeId { get; set; }
    public clsBaseInfo OffOnStorehouseReceiptType { get; set; }
    public string OffOnStorehouseReceiptTypeName { get; set; }
    public clsBaseInfo StorehouseReceiptType { get; set; }
    public string StorehouseReceiptTypeName { get; set; }
    public long? DocumentNumber { get; set; }
    public string? NumOfDoc { get; set; }
    public ICollection<clsProductModelStoreHouseReceiptReturn> ProductModelStorehouseReceiptReturns { get; set; }
    public ICollection<clsAccountingHeadStoreHouseReceipt> AccountingHeadStorehouseReceipts { get; set; }
    public ICollection<clsStoreHouseReceiptPayingTypeMixed> StorehouseReceiptPayingTypeMixeds { get; set; }
    //public ICollection<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
    public ICollection<clsStoreHouseReceiptOtherCurrency> StorehouseReceiptOtherCurrencies { get; set; }
    public ICollection<clsStorehouseReceiptChequePaper> StorehouseReceiptChequePapers { get; set; }
}
