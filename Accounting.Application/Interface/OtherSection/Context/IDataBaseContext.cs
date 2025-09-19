using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;
using Accounting.Domain.Entities.AccountingHeadRole;
using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commission;
using Accounting.Domain.Entities.Cost;
using Accounting.Domain.Entities.CostCenter;
using Accounting.Domain.Entities.CreditLimitForCustomer;
using Accounting.Domain.Entities.DataBaseBackUp;
using Accounting.Domain.Entities.DefaultValues;
using Accounting.Domain.Entities.Distribute;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.FieldsForFilter;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.LanguageManager;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.PropertySubProperty;
using Accounting.Domain.Entities.QuestionSetting;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Accounting.Domain.Entities.Store.Menu;
using Accounting.Domain.Entities.Store.TabsContent;
using Accounting.Domain.Entities.Store.UserOrderAddress;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.Supplier;
using Accounting.Domain.Entities.Target;
using Accounting.Domain.Entities.ToolsOnForm;
using Accounting.Domain.Entities.UserManager;
using Accounting.Domain.Entities.VerificationCodeManagment;
using Accounting.Domain.Entities.Visitor;
using Accounting.Domain.Entities.WorkFollow;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Accounting.Application.Interface.OtherSection.Context;

public interface IDataBaseContext : IDisposable
{
    DbSet<clsUserInfo> Users { get; set; }
    DbSet<clsRole> Roles { get; set; }
    public DbSet<clsRoleTranslate> RoleTranslates { get; set; }
    DbSet<clsTask> Tasks { get; set; }
    DbSet<clsTaskTranslate> TaskTranslates { get; set; }
    DbSet<clsUserInRole> UserInRoles { get; set; }
    DbSet<clsRoleTask> RoleTasks { get; set; }
    DbSet<clsRoleTaskDate> RoleTaskDates { get; set; }
    //DbSet<clsLanguage> Languages { get; set; }
    public DbSet<clsRoleClaimJWT> RoleClaimJwts { get; set; }
    DbSet<clsLanguageKeyValue> LanguageKeyValues { get; set; }
    DbSet<clsLanguage_LanguageKeyValue> Language_LanguageKeyValues { get; set; }
    DbSet<clsUserIdentity> UserIdentities { get; set; }
    DbSet<clsFieldsForFilter> FieldsForFilters { get; set; }
    DbSet<clsCreditLimitForCustomer> CreditLimitForCustomers { get; set; }
    DbSet<clsProvinceCity> ProvinceCities { get; set; }
    DbSet<clsArea> Areas { get; set; }
    DbSet<clsRoute> Routes { get; set; }
    DbSet<clsRouteTranslate> RouteTranslates { get; set; }
    DbSet<clsCustomerPlaceInfo> CustomerPlaceInfo { get; set; }
    DbSet<clsCustomerPlaceInfoMoreInfoForApp> ClsCustomerPlaceInfoMoreInfoForApps { get; set; }
    DbSet<clsCustomerPlaceInfoOtherCallNumbers> CustomerPlaceInfoOtherCallNumbers { get; set; }
    DbSet<clsCustomerPlaceInfoSocialNumber> ClsCustomerPlaceInfoSocialNumbers { get; set; }
    DbSet<clsCompanyInfo> CompanyInfos { get; set; }
    DbSet<clsCustomerPlaceInfoClass> CustomerPlaceInfoClasses { get; set; }
    DbSet<clsGuild> Guilds { get; set; }
    DbSet<clsUserInfoGuilds> UserInfoGuildses { get; set; }
    DbSet<clsUserInfoBankRank> UserInfoBankRanks { get; set; }
    DbSet<clsVerificationCode> VerificationCodes { get; set; }
    DbSet<clsCostCenter> CostCenters { get; set; }
    DbSet<clsCostCenterHistory> CostCenterHistories { get; set; }
    DbSet<clsAccountingHead> AccountingHeads { get; set; }
    DbSet<clsAccountingHeadRequiredDetailed> AccountingHeadRequiredDetaileds { get; set; }
    DbSet<clsAccountingHeadRequiredDetailedValue> AccountingHeadRequiredDetailedValues { get; set; }
    DbSet<clsDocumentHistory> DocumentHistories { get; set; }
    DbSet<clsDocument> Documents { get; set; }
    DbSet<clsDocumentDetailsChequePaperPaid> DocumentDetailsChequePaperPaids { get; set; }
    DbSet<clsDocumentDetailsChequePaperReceived> DocumentDetailsChequePaperReceiveds { get; set; }
    DbSet<clsDocumentOtherCurrency> DocumentOtherCurrencies { get; set; }
    DbSet<clsDocumentDetails> DocumentDetailses { get; set; }
    DbSet<clsDocumentDetailsHistory> DocumentDetailsHistories { get; set; }
    DbSet<clsDocumentHistoryDocumentDetailsReview> clsDocumentHistoryDocumentDetailsReviewes { get; set; }
    DbSet<clsDocumentDetailsOtherCurrency> DocumentDetailsOtherCurrencies { get; set; }
    DbSet<clsUserPercentOff> UserPercentOffs { get; set; }
    DbSet<clsDefaultValues> DefaultValueses { get; set; }
    DbSet<clsUserGroup> UserGroups { get; set; }
    DbSet<clsFunctionsRelatedToTask> FunctionsRelatedToTasks { get; set; }
    DbSet<clsBackUpHistory> BackUpHistories { get; set; }
    DbSet<clsBaseInfoType> BaseInfoTypes { get; set; }
    DbSet<clsBaseInfo> BaseInfos { get; set; }
    DbSet<clsAccountingHeadCostCenter> AccountingHeadCostCenters { get; set; }
    DbSet<clsAccountingHeadRoles> AccountingHeadRoles { get; set; }
    DbSet<clsAccountingHeadRolesDate> AccountingHeadRolesDates { get; set; }
    DbSet<clsDocumentDetailsCostCenter> DocumentDetailsCostCenters { get; set; }
    DbSet<clsAccountingHeadCostCenterSelectedCostCenterGroup> AccountingHeadCostCenterSelectedCostCenterGroups { get; set; }
    DbSet<clsUserInfoUserGroup> UserInfoUserGroups { get; set; }
    DbSet<clsAccountingHeadUserGroup> AccountingHeadUserGroups { get; set; }
    DbSet<clsDocumentDetailsFilesMedia> DocumentDetailsFilesMedia { get; set; }
    DbSet<clsRoleTaskFunctionsRelatedToTask> RoleTaskFunctionsRelatedToTasks { get; set; }
    DbSet<clsRoleTaskFunctionsRelatedToTaskDate> RoleTaskFunctionsRelatedToTaskDates { get; set; }
    DbSet<clsRoleTaskReadWrite> RoleTaskReadWrites { get; set; }
    DbSet<clsRoleTaskReadWriteDate> RoleTaskReadWriteDates { get; set; }
    DbSet<clsStorehouse> Storehouses { get; set; }
    DbSet<clsStorehouseAddress> StorehouseAddresses { get; set; }
    DbSet<clsStorehouseReponsible> StorehouseReponsibles { get; set; }
    DbSet<clsProperty> Properties { get; set; }
    DbSet<clsSubProperty> SubProperties { get; set; }
    DbSet<clsPropertySubProperty> PropertySubProperties { get; set; }
    DbSet<clsProductModelPropertySubPropertySize> ProductModelPropertySubPropertySizes { get; set; }
    DbSet<clsProductModelPropertySubProperty> ProductModelPropertySubProperties { get; set; }
    DbSet<clsProductModelUnitSize> ProductModelUnitSizes { get; set; }
    DbSet<clsProductModelUnit> ProductModelUnits { get; set; }
    DbSet<clsProductModelStorehouse> ProductModelStorehouses { get; set; }
    DbSet<clsProductModelOffCommission> ProductModelOffCommissions { get; set; }
    DbSet<clsProductModelOffCommissionVisitor> ProductModelOffCommissionVisitors { get; set; }
    DbSet<clsProductModelStorehouseMaxMinAndOrderPoint> ProductModelStorehouseMaxMinAndOrderPoints { get; set; }
    DbSet<clsProductModel> ProductModels { get; set; }
    DbSet<clsProduct> Products { get; set; }
    DbSet<clsProductCategory> ProductCategories { get; set; }
    DbSet<clsCategory> Categories { get; set; }
    DbSet<clsProductModelBarcode> ProductModelBarcodes { get; set; }
    DbSet<clsSetting> Settings { get; set; }
    DbSet<clsQuestionSetting> QuestionSettings { get; set; }
    DbSet<clsQuestionSettingTranslate> QuestionSettingTranslates { get; set; }
    DbSet<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForRecieptses { get; set; }
    DbSet<clsStoreHouseReceipt> StoreHouseReceipts { get; set; }
    DbSet<clsStoreHouseReceiptReturn> StoreHouseReceiptReturns { get; set; }
    DbSet<clsStoreHouseReceiptHistory> StoreHouseReceiptHistories { get; set; }
    DbSet<clsStoreHouseReceiptReturnHistory> StoreHouseReceiptReturnHistories { get; set; }
    DbSet<clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview> StoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReviews { get; set; }
    DbSet<clsProductModelStoreHouseReceipt> ProductModelStoreHouseReceipts { get; set; }
    DbSet<clsProductModelStoreHouseReceiptReturn> ProductModelStoreHouseReceiptReturns { get; set; }
    DbSet<clsProductModelStoreHouseReceiptHistory> ProductModelStoreHouseReceiptHistories { get; set; }
    DbSet<clsStorehouseReceiptChequePaperHistory> StorehouseReceiptChequePaperHistories { get; set; }
    DbSet<clsStoreHouseReceiptHistoryProductModelSHRReview> StoreHouseReceiptHistoryProductModelSHRReviews { get; set; }
    DbSet<clsStoreHouseReceiptHistoryChequePaperReview> StoreHouseReceiptHistoryChequePaperReviews { get; set; }
    DbSet<clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview> StoreHouseReceiptHistoryPayingTypeMixedChequePaperReviews { get; set; }
    DbSet<clsStoreHouseReceiptPayingTypeMixedChequePaperHistory> StoreHouseReceiptPayingTypeMixedChequePaperHistories { get; set; }
    DbSet<clsProductModelStoreHouseReceiptValues> ProductModelStoreHouseReceiptValuess { get; set; }
    DbSet<clsStoreHouseReceiptOtherCurrency> StoreHouseReceiptOtherCurrencies { get; set; }
    DbSet<clsProductModelStoreHouseReceiptPropertySubProperty> ProductModelStoreHouseReceiptPropertySubProperties { get; set; }
    DbSet<clsSellPricesProductModelStock> SellPricesProductModelStocks { get; set; }
    //DbSet<clsSellPricesProductModelPropertySubProperty> SellPricesProductModelPropertySubProperties { get; set; }
    DbSet<clsAccountingHeadStoreHouseReceipt> AccountingHeadStoreHouseReceipts { get; set; }
    DbSet<clsAccountingHeadSellFactor> AccountingHeadSellFactors { get; set; }
    DbSet<clsStoreHouseReceiptPayingTypeMixed> StoreHouseReceiptPayingTypeMixeds { get; set; }
    DbSet<clsProductModelStockSellFactor> ProductModelStockSellFactors { get; set; }


    DbSet<clsProductModelStockSellFactorReturn> ProductModelStockSellFactorReturns { get; set; }
    DbSet<clsProductModelStockSellFactorHistory> ProductModelStockSellFactorHistories { get; set; }
    //DbSet<clsProductModelSellFactorValues> ProductModelSellFactorValueses { get; set; }
    DbSet<clsSellFactor> SellFactors { get; set; }
    DbSet<clsSellFactorReturn> SellFactorReturns { get; set; }
    DbSet<clsSellFactorHistory> SellFactorHistories { get; set; }
    DbSet<clsSellFactorReturnHistory> SellFactorReturnHistories { get; set; }
    DbSet<clsSellFactorHistoryProductModelStockSellFactorReview> SellFactorHistoryProductModelStockSellFactorReviews { get; set; }
    DbSet<clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview> SellFactorReturnHistoryProductModelStockSellFactorReturnReviews { get; set; }
    DbSet<clsSellFactorHistoryChequePaperReview> SellFactorHistoryChequePaperReviews { get; set; }
    DbSet<clsSellFactorChequePaperHistory> SellFactorChequePaperHistories { get; set; }
    DbSet<clsSellFactorPayingTypeMixedChequePaperHistory> SellFactorPayingTypeMixedChequePaperHistories { get; set; }
    DbSet<clsSellFactorDocumentDetails> SellFactorDocumentDetailses { get; set; }
    DbSet<clsSellFactorReturnDocumentDetails> SellFactorReturnDocumentDetailses { get; set; }
    DbSet<clsStorehouseReceiptDocumentDetails> StorehouseReceiptDocumentDetailses { get; set; }
    DbSet<clsStorehouseReceiptReturnDocumentDetails> StorehouseReceiptReturnDocumentDetailses { get; set; }
    DbSet<clsSellFactorPaied> SellFactorPaieds { get; set; }
    DbSet<clsSellFactorOtherCurrency> SellFactorOtherCurrencies { get; set; }
    DbSet<clsSellFactorPayingTypeMixed> SellFactorPayingTypeMixeds { get; set; }
    DbSet<clsSellFactorRequesterReceiver> SellFactorRequesterReceivers { get; set; }
    //DbSet<clsSellFactorVisitor> SellFactorVisitors { get; set; }
    DbSet<clsCategoryOffCommission> CategoryOffCommissions { get; set; }
    DbSet<clsCategoryOffCommissionVisitor> CategoryOffCommissionVisitors { get; set; }
    DbSet<clsWorkFollow> WorkFollows { get; set; }
    DbSet<clsWorkFollowEvent> WorkFollowEvents { get; set; }
    DbSet<clsWorkFollowEventState> WorkFollowEventStates { get; set; }
    DbSet<clsWorkFollowLevel> WorkFollowLevels { get; set; }
    DbSet<clsWorkFollowActiveDeActiveDate> WorkFollowActiveDeActiveDates { get; set; }
    DbSet<clsMedia> Medias { get; set; }
    DbSet<clsCategoryMedia> CategoryMedias { get; set; }
    DbSet<clsProductMedia> ProductMedias { get; set; }
    DbSet<clsProductModelMedia> ProductModelMedias { get; set; }
    DbSet<clsUserInfoMedia> UserInfoMedias { get; set; }
    DbSet<clsCustomerPlaceMedia> CustomerPlaceMedias { get; set; }
    DbSet<clsSupplierCircularMedia> SupplierCircularMedias { get; set; }
    DbSet<clsProductGuild> ProductGuilds { get; set; }
    DbSet<clsUserMoreInfo> UserMoreInfos { get; set; }
    DbSet<clsVisitorExtraFactor> VisitorExtraFactors { get; set; }
    DbSet<clsUserBascketFavoriteStore> UserBascketFavoriteStores { get; set; }
    DbSet<clsBascketFavoriteStoreProductModels> BascketFavoriteStoreProductModelses { get; set; }
    DbSet<clsProductModelStock> ProductModelStocks { get; set; }
    DbSet<clsProductModelStockPropertySubProperty> ProductModelStockPropertySubProperties { get; set; }
    DbSet<clsProductModelStockHistory> ProductModelStockHistories { get; set; }
    DbSet<clsUserInfoSocialNumber> UserInfoSocialNumbers { get; set; }
    DbSet<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadStoreHouseReceiptPayingTypeMixeds { get; set; }
    DbSet<clsAccountingHeadSellFactorPayingTypeMixed> AccountingHeadSellFactorPayingTypeMixeds { get; set; }
    DbSet<clsBank> Banks { get; set; }
    DbSet<clsBranchBank> BranchBanks { get; set; }
    DbSet<clsBankAccount> BankAccounts { get; set; }
    DbSet<clsChequeBook> ChequeBooks { get; set; }
    DbSet<clsChequePaper> ChequePapers { get; set; }
    DbSet<clsDocumentDetailsRequiredDetailedValue> DocumentDetailsRequiredDetailedValues { get; set; }
    DbSet<clsStorehouseReceiptChequePaper> StorehouseReceiptChequePapers { get; set; }
    DbSet<clsStoreHouseReceiptPayingTypeMixedChequePaper> StoreHouseReceiptPayingTypeMixedChequePapers { get; set; }
    DbSet<clsUserInfoOtherCallNumbers> UserInfoOtherCallNumberses { get; set; }
    DbSet<clsUserMoreInfoCustomerForApp> UserMoreInfoCustomerForApps { get; set; }
    DbSet<clsUserInfoTemp> UserInfoTemps { get; set; }
    DbSet<clsMenu> Menus { get; set; }
    DbSet<clsMenuPropertySubProperty> MenuPropertySubPropertys { get; set; }
    DbSet<clsUserAddress> UserAddresses { get; set; }
    DbSet<clsProductModelStockStoreSellPriceHistory> ProductModelStockStoreSellPriceHistories { get; set; }
    DbSet<clsProductModelOffInDate> ProductModelOffInDates { get; set; }
    DbSet<clsProductModelOffInDateDetailsGift> ProductModelOffInDateDetailsGifts { get; set; }
    DbSet<clsProductModelOffInDateDetailsGiftValues> ProductModelOffInDateDetailsGiftValues { get; set; }
    DbSet<clsProductModelOffInDateDetailsOff> ProductModelOffInDateDetailsOffs { get; set; }
    DbSet<clsProductModelTranslate> ProductModelTranslates { get; set; }
    DbSet<clsProductTranslate> ProductTranslates { get; set; }
    DbSet<clsUserToken> MyUserTokens { get; set; }
    DbSet<clsBrand> Brands { get; set; }
    DbSet<clsBrandMedia> BrandMedias { get; set; }
    DbSet<clsGuildMedia> GuildMedias { get; set; }
    DbSet<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
    DbSet<clsStoreHouseReceiptPayingTypeMixedDocsMedia> StoreHouseReceiptPayingTypeMixedDocsMedias { get; set; }
    DbSet<clsCategoryTranslate> CategoryTranslates { get; set; }
    DbSet<clsBaseInfoTranslate> BaseInfoTranslates { get; set; }
    DbSet<clsBaseInfoTypeTranslate> BaseInfoTypeTranslates { get; set; }
    DbSet<clsPropertyTranslate> PropertyTranslates { get; set; }
    DbSet<clsSubPropertyTranslate> SubPropertyTranslates { get; set; }
    DbSet<clsTabsContent> TabsContents { get; set; }
    DbSet<clsBrandTranslate> BrandTranslates { get; set; }
    DbSet<clsMenuTranslate> MenuTranslates { get; set; }
    DbSet<clsGuildsTranslate> GuildsTranslates { get; set; }
    DbSet<clsStorehouseTranslate> StorehouseTranslates { get; set; }
    DbSet<clsUserGroupTranslate> UserGroupTranslates { get; set; }
    DbSet<clsUserTokenJWT> UserTokenJwts { get; set; }
    DbSet<clsProvinceCityTranslate> ProvinceCityTranslates { get; set; }
    DbSet<clsAreaTranslate> AreaTranslates { get; set; }
    DbSet<clsSellFactorChequePaper> SellFactorChequePapers { get; set; }
    DbSet<clsSellFactorPayingTypeMixedChequePaper> SellFactorPayingTypeMixedChequePapers { get; set; }
    DbSet<clsUserOrderAddress> UserOrderAddresss { get; set; }
    DbSet<clsAccountingHeadTranslate> AccountingHeadTranslates { get; set; }
    DbSet<clsCustomerPlaceInfoGuild> CustomerPlaceInfoGuilds { get; set; }
    DbSet<clsFinancialYear> FinancialYears { get; set; }
    DbSet<clsCircular> Circulars { get; set; }
    DbSet<clsCircularStep> CircularSteps { get; set; }
    DbSet<clsCircularStepHistory> CircularStepHistories { get; set; }
    DbSet<clsCircularStepPrize> CircularStepPrizes { get; set; }
    DbSet<clsCircularPropertySubProperty> CircularPropertySubProperties { get; set; }
    DbSet<clsOutOfFinancialYear> OutOfFinancialYear { get; set; }
    DbSet<clsCommissionGrade> CommissionGrades { get; set; }
    DbSet<clsVisitorTarget> VisitorTargets { get; set; }
    DbSet<clsVisitorTargetHistory> VisitorTargetHistories { get; set; }
    DbSet<clsVisitorTargetProduct> VisitorTargetProducts { get; set; }
    DbSet<clsVisitorTargetProductHistory> VisitorTargetProductHistories { get; set; }
    DbSet<clsVisitorTargetProductDetail> VisitorTargetProductDetails { get; set; }
    DbSet<clsCategoryGuild> CategoriesGuilds { get; set; }
    DbSet<clsVisitorDailyPlan> VisitorDailyPlans { get; set; }
    DbSet<clsVisitor> Visitors { get; set; }
    DbSet<clsVisitorGuild> VisitorGuilds { get; set; }
    DbSet<clsOutgoingRemittance> OutgoingRemittances { get; set; }
    DbSet<clsOutgoingRemittanceFactor> OutgoingRemittancesFactors { get; set; }
    DbSet<clsHoliday> Holidays { get; set; }
    #region Supplier
    DbSet<clsSupplierCircular> SupplierCirculars { get; set; }
    DbSet<clsSupplierCorrespondence> SupplierCorrespondences { get; set; }
    DbSet<clsSupplierCorrespondenceMedia> SupplierCorrespondenceMedias { get; set; }
    DbSet<clsSupplierInfoAddresses> SupplierInfoAddressess { get; set; }
    DbSet<clsSupplierInfos> SupplierInfoses { get; set; }
    #endregion
    DbSet<clsRegistrationByMobile> RegistrationByMobile { get; set; }
    DbSet<clsInvoiceDraft> InvoiceDrafts { get; set; }
    DbSet<clsInvoiceDraftProduct> InvoiceDraftProducts { get; set; }
    DbSet<clsSendDebtSmsLog> SendDebtSmsLogs { get; set; }
    DbSet<clsCustomerPlaceInvoiceDraft> CustomerPlaceInvoiceDrafts { get; set; }
    DbSet<clsCustomerPlaceInvoiceDraftProduct> CustomerPlaceInvoiceDraftProducts { get; set; }
    DbSet<clsProductModelStockGiftSellFactor> ProductModelStockGiftSellFactor { get; set; }
    DbSet<clsCurrencyConversionRate> CurrencyConversionRates { get; set; }
    ChangeTracker ChangeTracker { get; }

    #region Visitor plan entities

    DbSet<clsVisitorBasePlan> VisitorBasePlans { get; set; }
    DbSet<clsVisitorBasePlanRoute> VisitorBasePlanRoutes { get; set; }
    DbSet<clsVisitorBasePlaneCustomGuildAndCategory> VisitorBasePlaneCustomGuildsAndCategories { get; set; }
    DbSet<clsVisitorBasePlanRouteCustomGuildAndCategory> VisitorBasePlanRouteCustomGuildsAndCategories { get; set; }

    #endregion
    int SaveChanges(bool acceptAllChangesOnSuccess);
    int SaveChanges();
    Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken());
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken());
    EntityEntry Entry(object entity);
    DbSet<TEntity> Set<TEntity>() where TEntity : class;
}