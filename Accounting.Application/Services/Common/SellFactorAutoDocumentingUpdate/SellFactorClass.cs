using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.SellFactor;

namespace Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;

public class SellFactorClass
{
    public Guid ID { get; set; }
    public string Code { get; set; }
    public Guid SellFactorPayingTypeId { get; set; }
    public clsBaseInfo SellFactorPayingType { get; set; }
    public Guid? UserBuyerId { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
    public Guid? VisitorId { get; set; }
    public clsUserInfo? UserBuyer { get; set; }
    public clsCustomerPlaceInfo? CustomerPlaceInfo { get; set; }
    public bool IsCarryPriceByOur { get; set; }
    public clsBaseInfo carryPriceType { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal? CarryPriceInBaseCurrency { get; set; }
    public decimal OffOnSellFactor { get; set; }
    public decimal OffOnSellFactorInBaseCurrency { get; set; }
    public Guid OffOnSellFactorTypeId { get; set; }
    public clsBaseInfo OffOnSellFactorType { get; set; }
    public string OffOnSellFactorTypeName { get; set; }
    public clsBaseInfo SellFactorType { get; set; }
    public string SellFactorTypeName { get; set; }
    public long? DocumentNumber { get; set; }
    public string? NumOfDoc { get; set; }
    public clsSellFactorOtherCurrency? OtherCurrency { get; set; }
    public ICollection<clsProductModelStockSellFactor> ProductModelSellFactors { get; set; }
    public ICollection<clsAccountingHeadSellFactor> AccountingHeadSellFactors { get; set; }
    public ICollection<clsSellFactorPayingTypeMixed> SellFactorPayingTypeMixeds { get; set; }
    //public ICollection<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
    public ICollection<clsSellFactorOtherCurrency> SellFactorOtherCurrencies { get; set; }
    public ICollection<clsSellFactorChequePaper> SellFactorChequePapers { get; set; }
}
