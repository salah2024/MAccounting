using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.DefaultValues;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.LanguageManager;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.PropertySubProperty;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.Store.Menu;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.ToolsOnForm;
using Accounting.Domain.Entities.UserManager;
using Accounting.Domain.Entities.WorkFollow;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Distribute;

namespace Accounting.Domain.Entities.BaseInfo;

[Table("tblBaseInfo")]
public class clsBaseInfo : clsBaseEntity
{
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
    public int Order { get; set; }
    [ForeignKey("BaseInfoType")]
    public Guid BaseInfoTypeId { get; set; }
    public virtual clsBaseInfoType BaseInfoType { get; set; }
    public virtual ICollection<clsDefaultValues> DefaultValues { get; set; }
    public virtual ICollection<clsAccountingHead> AccountingHeads { get; set; }
    public virtual ICollection<clsDocument> Documents { get; set; }
    public virtual ICollection<clsDocumentHistory> DocumentHistories { get; set; }
    public virtual ICollection<clsRoleTaskReadWrite> RoleTaskReadWrites { get; set; }
    public virtual ICollection<clsProductModelUnit> ProductModelUnits { get;set;}
    [NotMapped]
    public virtual ICollection<clsProductModelOffCommission> ProductModelOffCommissions { get; set; }
    public virtual ICollection<clsProductModelStorehouseMaxMinAndOrderPoint> ProductModelStorehouseMaxMinAndOrderPoints { get; set; }
    [NotMapped]
    public virtual ICollection<clsFunctionsRelatedToTask> FunctionsRelatedToTasks { get; set; }
    [NotMapped]
    public virtual ICollection<clsSetting> Settings { get; set; }
    [NotMapped]
    public virtual ICollection<clsSellPricesProductModelStock> SellPricesProductModels { get; set; }
    public virtual ICollection<clsDocumentDetailsOtherCurrency> DocumentDetailsOtherCurrencys { get; set; }
    [NotMapped]
    public virtual ICollection<clsStoreHouseReceipt> StoreHouseReceipts { get; set; }
    public virtual ICollection<clsStoreHouseReceipt> StoreHouseReceipts1 { get; set; }
    public virtual ICollection<clsStoreHouseReceipt> StoreHouseReceipts2 { get; set; }
    public virtual ICollection<clsProductModelStoreHouseReceiptValues> ProductModelStoreHouseReceiptValueses { get; set; }
    public virtual ICollection<clsProductModelStoreHouseReceipt> ProductModelStoreHouseReceipts { get; set; }
    public virtual ICollection<clsStoreHouseReceiptOtherCurrency> ProductModelStoreHouseReceiptOtherCurrencies { get; set; }
    public virtual ICollection<clsStoreHouseReceiptPayingTypeMixed> StoreHouseReceiptPayingTypeMixeds { get; set; }
    [NotMapped]
    public virtual ICollection<clsProductModelStockSellFactor> ProductModelSellFactors { get; set; }
    public virtual ICollection<clsSellFactorOtherCurrency> SellFactorOtherCurrencies { get; set; }
    [NotMapped]
    public virtual ICollection<clsCategoryOffCommission> CategoryOffCommissions { get; set; }
    public virtual ICollection<clsSellFactorPayingTypeMixed> SellFactorPayingTypeMixeds { get; set; }
    public virtual ICollection<clsLanguage_LanguageKeyValue> Language_LanguageKeyValues { get; set; }
    public virtual ICollection<clsUserInfo> UserInfos { get; set; }
    public virtual ICollection<clsWorkFollow> WorkFollows { get; set; }
    public virtual ICollection<clsMedia> Medias { get; set; }
    public virtual ICollection<clsSellFactor> SellFactors { get; set; }
    public virtual ICollection<clsSellFactor> SellFactors1 { get; set; }
    public virtual ICollection<clsSellFactor> SellFactorsSourceRequest { get; set; }
    public virtual ICollection<clsSellFactor> SellFactorOffTypes { get; set; }
    public virtual ICollection<clsSellFactor> OffTypeSellFactorOnCirculars { get; set; }
    public virtual ICollection<clsSellFactorHistory> OffTypeSellFactorOnCircularHistories { get; set; }
    public virtual ICollection<clsUserInfoSocialNumber> UserInfoSocialNumbers { get; set; } 
    public virtual ICollection<clsBankAccount> BankAccounts { get; set; }
    public virtual ICollection<clsChequeBook> ChequeBooks { get; set; }
    public virtual ICollection<clsChequePaper> ChequePapers { get; set; }
    public virtual ICollection<clsCustomerPlaceInfo> CustomerPlaceInfos { get; set; }
    public virtual ICollection<clsMenu> Menus { get; set; }
    public ICollection<clsProductModelOffInDate> ProductModelOffInDates { get; set; }
    public ICollection<clsProductModelOffInDateDetailsOff> ProductModelStockOffInDateDetailsOffs { get; set; }
    public ICollection<clsProductModelOffInDateDetailsGift> ProductModelOffInDateDetailsGifts { get; set; }
    public ICollection<clsProductModelOffInDateDetailsGiftValues> ProductModelOffInDateDetailsGiftValues { get; set; }
    public ICollection<clsProductModelTranslate> ProductModelTranslates { get; set; }
    public ICollection<clsProductTranslate> ProductTranslates { get; set; }
    public ICollection<clsBaseInfoTranslate> BaseInfoTranslates { get; set; }
    public ICollection<clsCategoryTranslate> CategoryTranslates { get; set; }
    public ICollection<clsPropertyTranslate> PropertyTranslates { get; set; }
    public ICollection<clsMenuTranslate> MenuTranslates { get; set; }
    public ICollection<clsSubPropertyTranslate> SubPropertyTranslates { get; set; }
    public ICollection<clsUserInfoOtherCallNumbers> UserInfoOtherCallNumberses { get; set; }
    public ICollection<clsProductModelStoreHouseReceipt> TaxAndTollTypes { get; set; }
    public ICollection<clsCustomerPlaceInfoClass> CustomerPlaceInfoCalsses { get; set; }
    public ICollection<clsAccountingHeadTranslate> AccountingHeadTranslates { get; set; }
    [InverseProperty(nameof(clsCircularStep.DiscountType))]
    public ICollection<clsCircularStep> CircularStepDiscountTypes { get; set; }
    [InverseProperty(nameof(clsCircularStep.Unit))]
    public ICollection<clsCircularStep> CircularStepUnits { get; set; }
    public ICollection<clsProductModelStockSellFactorHistory> ProductModelStockSellFactorHistoryVisitorPoorsants { get; set; }
    public ICollection<clsProductModelStockSellFactorHistory> ProductModelStockSellFactorHistoryOffTypes { get; set; }
    public ICollection<clsSellFactorHistory> SellFactorHistoryOffTypes { get; set; }
    public ICollection<clsSellFactorHistory> SellFactorHistoryCarryPriceTypes { get; set; }
    public ICollection<clsSellFactorHistory> SellFactorTypes { get; set; }
    public ICollection<clsSellFactorHistory> SellFactorPayingTypes { get; set; }
    public ICollection<clsStoreHouseReceiptHistory> StoreHouseReceiptHistoryOffTypes { get; set; }
    public ICollection<clsStoreHouseReceiptHistory> StoreHouseReceiptHistoryPayingType { get; set; }
    public ICollection<clsStoreHouseReceiptHistory> StoreHouseReceiptHistorycarryPriceType { get; set; }
    public ICollection<clsStoreHouseReceiptHistory> StoreHouseReceiptHistoryReceiptType { get; set; }
    public ICollection<clsProductModel> ProductModelProfitRateType { get; set; }
    //public ICollection<clsSupplierDetails> SupplierDetailses { get; set; }
}