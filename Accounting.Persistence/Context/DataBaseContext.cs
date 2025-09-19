using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;
using Accounting.Domain.Entities.AccountingHeadRole;
using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commission;
using Accounting.Domain.Entities.Cost;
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
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Accounting.Domain.Entities.Store.Menu;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.ToolsOnForm;
using Accounting.Domain.Entities.UserManager;
using Accounting.Domain.Entities.VerificationCodeManagment;
using Accounting.Domain.Entities.WorkFollow;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Accounting.Domain.Entities.Store.TabsContent;
using Accounting.Domain.Entities.Store.UserOrderAddress;
using Accounting.Domain.Entities.QuestionSetting;
using Accounting.Domain.Entities.Target;
using Accounting.Domain.Entities.Visitor;
using Accounting.Domain.Entities.CostCenter;
using DbLogger.Core.Domain;
using Accounting.Domain.Entities.Supplier;

namespace Accounting.Persistence.Context;

public class DataBaseContext(DbContextOptions<DataBaseContext> options) :
    IdentityDbContext<clsUserInfo, clsRole, Guid, UserClaim, clsUserInRole, UserLogin, RoleClaim, UserToken>(options),
    IDataBaseContext
{
    public DbSet<clsRoleTranslate> RoleTranslates { get; set; }
    public DbSet<clsTask> Tasks { get; set; }
    public DbSet<clsTaskTranslate> TaskTranslates { get; set; }
    public DbSet<clsUserInRole> UserInRoles { get; set; }
    public DbSet<clsRoleTask> RoleTasks { get; set; }
    public DbSet<clsRoleClaimJWT> RoleClaimJwts { get; set; }
    public DbSet<clsRoleTaskDate> RoleTaskDates { get; set; }
    //public DbSet<clsLanguage> Languages { get; set; }
    public DbSet<clsLanguageKeyValue> LanguageKeyValues { get; set; }
    public DbSet<clsLanguage_LanguageKeyValue> Language_LanguageKeyValues { get; set; }
    public DbSet<clsUserIdentity> UserIdentities { get; set; }
    public DbSet<clsFieldsForFilter> FieldsForFilters { get; set; }
    public DbSet<clsCreditLimitForCustomer> CreditLimitForCustomers { get; set; }
    public DbSet<clsProvinceCity> ProvinceCities { get; set; }
    public DbSet<clsArea> Areas { get; set; }
    public DbSet<clsRoute> Routes { get; set; }
    public DbSet<clsRouteTranslate> RouteTranslates { get; set; }
    public DbSet<clsCustomerPlaceInfo> CustomerPlaceInfo { get; set; }
    public DbSet<clsCustomerPlaceInfoMoreInfoForApp> ClsCustomerPlaceInfoMoreInfoForApps { get; set; }
    public DbSet<clsCustomerPlaceInfoOtherCallNumbers> CustomerPlaceInfoOtherCallNumbers { get; set; }
    public DbSet<clsCustomerPlaceInfoSocialNumber> ClsCustomerPlaceInfoSocialNumbers { get; set; }
    public DbSet<clsCompanyInfo> CompanyInfos { get; set; }
    public DbSet<clsCustomerPlaceInfoClass> CustomerPlaceInfoClasses { get; set; }
    public DbSet<clsGuild> Guilds { get; set; }
    public DbSet<clsUserInfoGuilds> UserInfoGuildses { get; set; }
    public DbSet<clsUserInfoBankRank> UserInfoBankRanks { get; set; }
    public DbSet<clsVerificationCode> VerificationCodes { get; set; }
    public DbSet<clsCostCenter> CostCenters { get; set; }
    public DbSet<clsCostCenterHistory> CostCenterHistories { get; set; }
    public DbSet<clsAccountingHead> AccountingHeads { get; set; }
    public DbSet<clsAccountingHeadRequiredDetailed> AccountingHeadRequiredDetaileds { get; set; }
    public DbSet<clsAccountingHeadRequiredDetailedValue> AccountingHeadRequiredDetailedValues { get; set; }
    public DbSet<clsDocumentHistory> DocumentHistories { get; set; }
    public DbSet<clsDocument> Documents { get; set; }
    public DbSet<clsDocumentOtherCurrency> DocumentOtherCurrencies { get; set; }
    public DbSet<clsDocumentDetails> DocumentDetailses { get; set; }
    public DbSet<clsDocumentDetailsHistory> DocumentDetailsHistories { get; set; }
    public DbSet<clsDocumentHistoryDocumentDetailsReview> clsDocumentHistoryDocumentDetailsReviewes { get; set; }
    public DbSet<clsDocumentDetailsChequePaperPaid> DocumentDetailsChequePaperPaids { get; set; }
    public DbSet<clsDocumentDetailsChequePaperReceived> DocumentDetailsChequePaperReceiveds { get; set; }
    public DbSet<clsDocumentDetailsOtherCurrency> DocumentDetailsOtherCurrencies { get; set; }
    public DbSet<clsUserPercentOff> UserPercentOffs { get; set; }
    public DbSet<clsDefaultValues> DefaultValueses { get; set; }
    public DbSet<clsUserGroup> UserGroups { get; set; }
    public DbSet<clsFunctionsRelatedToTask> FunctionsRelatedToTasks { get; set; }
    public DbSet<clsBackUpHistory> BackUpHistories { get; set; }
    public DbSet<clsBaseInfoType> BaseInfoTypes { get; set; }
    public DbSet<clsBaseInfo> BaseInfos { get; set; }
    public DbSet<clsAccountingHeadCostCenter> AccountingHeadCostCenters { get; set; }
    public DbSet<clsAccountingHeadRoles> AccountingHeadRoles { get; set; }
    public DbSet<clsAccountingHeadRolesDate> AccountingHeadRolesDates { get; set; }
    public DbSet<clsDocumentDetailsCostCenter> DocumentDetailsCostCenters { get; set; }
    public DbSet<clsAccountingHeadCostCenterSelectedCostCenterGroup> AccountingHeadCostCenterSelectedCostCenterGroups { get; set; }
    public DbSet<clsUserInfoUserGroup> UserInfoUserGroups { get; set; }
    public DbSet<clsAccountingHeadUserGroup> AccountingHeadUserGroups { get; set; }
    public DbSet<clsDocumentDetailsFilesMedia> DocumentDetailsFilesMedia { get; set; }
    public DbSet<clsRoleTaskFunctionsRelatedToTask> RoleTaskFunctionsRelatedToTasks { get; set; }
    public DbSet<clsRoleTaskFunctionsRelatedToTaskDate> RoleTaskFunctionsRelatedToTaskDates { get; set; }
    public DbSet<clsRoleTaskReadWrite> RoleTaskReadWrites { get; set; }
    public DbSet<clsRoleTaskReadWriteDate> RoleTaskReadWriteDates { get; set; }
    public DbSet<clsStorehouse> Storehouses { get; set; }
    public DbSet<clsStorehouseAddress> StorehouseAddresses { get; set; }
    public DbSet<clsStorehouseReponsible> StorehouseReponsibles { get; set; }
    public DbSet<clsProperty> Properties { get; set; }
    public DbSet<clsSubProperty> SubProperties { get; set; }
    public DbSet<clsPropertySubProperty> PropertySubProperties { get; set; }
    public DbSet<clsProductModelPropertySubPropertySize> ProductModelPropertySubPropertySizes { get; set; }
    public DbSet<clsProductModelPropertySubProperty> ProductModelPropertySubProperties { get; set; }
    public DbSet<clsProductModelUnitSize> ProductModelUnitSizes { get; set; }
    public DbSet<clsProductModelUnit> ProductModelUnits { get; set; }
    public DbSet<clsProductModelStorehouse> ProductModelStorehouses { get; set; }
    //public DbSet<clsProductModelSize> ProductModelSizes { get; set; }
    public DbSet<clsProductModelOffCommission> ProductModelOffCommissions { get; set; }
    public DbSet<clsProductModelOffCommissionVisitor> ProductModelOffCommissionVisitors { get; set; }
    public DbSet<clsProductModelStorehouseMaxMinAndOrderPoint> ProductModelStorehouseMaxMinAndOrderPoints { get; set; }
    public DbSet<clsProductModel> ProductModels { get; set; }
    public DbSet<clsProduct> Products { get; set; }
    public DbSet<clsProductCategory> ProductCategories { get; set; }
    public DbSet<clsCategory> Categories { get; set; }
    public DbSet<clsProductModelBarcode> ProductModelBarcodes { get; set; }
    public DbSet<clsSetting> Settings { get; set; }
    public DbSet<clsQuestionSetting> QuestionSettings { get; set; }
    public DbSet<clsQuestionSettingTranslate> QuestionSettingTranslates { get; set; }
    public DbSet<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForRecieptses { get; set; }
    public DbSet<clsStoreHouseReceipt> StoreHouseReceipts { get; set; }
    public DbSet<clsStoreHouseReceiptReturn> StoreHouseReceiptReturns { get; set; }
    public DbSet<clsStoreHouseReceiptHistory> StoreHouseReceiptHistories { get; set; }
    public DbSet<clsStoreHouseReceiptReturnHistory> StoreHouseReceiptReturnHistories { get; set; }
    public DbSet<clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview> StoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReviews { get; set; }
    public DbSet<clsProductModelStoreHouseReceipt> ProductModelStoreHouseReceipts { get; set; }
    public DbSet<clsProductModelStoreHouseReceiptReturn> ProductModelStoreHouseReceiptReturns { get; set; }
    public DbSet<clsProductModelStoreHouseReceiptHistory> ProductModelStoreHouseReceiptHistories { get; set; }
    public DbSet<clsStorehouseReceiptChequePaperHistory> StorehouseReceiptChequePaperHistories { get; set; }
    public DbSet<clsStoreHouseReceiptHistoryProductModelSHRReview> StoreHouseReceiptHistoryProductModelSHRReviews { get; set; }
    public DbSet<clsStoreHouseReceiptHistoryChequePaperReview> StoreHouseReceiptHistoryChequePaperReviews { get; set; }
    public DbSet<clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview> StoreHouseReceiptHistoryPayingTypeMixedChequePaperReviews { get; set; }
    public DbSet<clsStoreHouseReceiptPayingTypeMixedChequePaperHistory> StoreHouseReceiptPayingTypeMixedChequePaperHistories { get; set; }
    public DbSet<clsProductModelStoreHouseReceiptValues> ProductModelStoreHouseReceiptValuess { get; set; }
    public DbSet<clsStoreHouseReceiptOtherCurrency> StoreHouseReceiptOtherCurrencies { get; set; }
    public DbSet<clsProductModelStoreHouseReceiptPropertySubProperty> ProductModelStoreHouseReceiptPropertySubProperties { get; set; }
    public DbSet<clsSellPricesProductModelStock> SellPricesProductModelStocks { get; set; }
    //public DbSet<clsSellPricesProductModelPropertySubProperty> SellPricesProductModelPropertySubProperties { get; set; }
    public DbSet<clsAccountingHeadStoreHouseReceipt> AccountingHeadStoreHouseReceipts { get; set; }
    public DbSet<clsStoreHouseReceiptPayingTypeMixed> StoreHouseReceiptPayingTypeMixeds { get; set; }
    public DbSet<clsAccountingHeadSellFactor> AccountingHeadSellFactors { get; set; }
    public DbSet<clsProductModelStockSellFactor> ProductModelStockSellFactors { get; set; }
    public DbSet<clsProductModelStockSellFactorReturn> ProductModelStockSellFactorReturns { get; set; }
    public DbSet<clsProductModelStockSellFactorHistory> ProductModelStockSellFactorHistories { get; set; }

    //public DbSet<clsProductModelSellFactorValues> ProductModelSellFactorValueses { get; set; }
    public DbSet<clsSellFactor> SellFactors { get; set; }
    public DbSet<clsSellFactorReturn> SellFactorReturns { get; set; }
    public DbSet<clsSellFactorHistory> SellFactorHistories { get; set; }
    public DbSet<clsSellFactorReturnHistory> SellFactorReturnHistories { get; set; }
    public DbSet<clsSellFactorHistoryProductModelStockSellFactorReview> SellFactorHistoryProductModelStockSellFactorReviews { get; set; }
    public DbSet<clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview> SellFactorReturnHistoryProductModelStockSellFactorReturnReviews { get; set; }
    public DbSet<clsSellFactorHistoryChequePaperReview> SellFactorHistoryChequePaperReviews { get; set; }
    public DbSet<clsSellFactorChequePaperHistory> SellFactorChequePaperHistories { get; set; }
    public DbSet<clsSellFactorPayingTypeMixedChequePaperHistory> SellFactorPayingTypeMixedChequePaperHistories { get; set; }
    public DbSet<clsSellFactorPaied> SellFactorPaieds { get; set; }
    public DbSet<clsSellFactorDocumentDetails> SellFactorDocumentDetailses { get; set; }
    public DbSet<clsSellFactorReturnDocumentDetails> SellFactorReturnDocumentDetailses { get; set; }
    public DbSet<clsStorehouseReceiptDocumentDetails> StorehouseReceiptDocumentDetailses { get; set; }
    public DbSet<clsStorehouseReceiptReturnDocumentDetails> StorehouseReceiptReturnDocumentDetailses { get; set; }
    public DbSet<clsSellFactorOtherCurrency> SellFactorOtherCurrencies { get; set; }
    public DbSet<clsSellFactorPayingTypeMixed> SellFactorPayingTypeMixeds { get; set; }
    public DbSet<clsSellFactorRequesterReceiver> SellFactorRequesterReceivers { get; set; }
    //public DbSet<clsSellFactorVisitor> SellFactorVisitors { get; set; }
    public DbSet<clsCategoryOffCommission> CategoryOffCommissions { get; set; }
    public DbSet<clsCategoryOffCommissionVisitor> CategoryOffCommissionVisitors { get; set; }
    public DbSet<clsWorkFollow> WorkFollows { get; set; }
    public DbSet<clsWorkFollowEvent> WorkFollowEvents { get; set; }
    public DbSet<clsWorkFollowEventState> WorkFollowEventStates { get; set; }
    public DbSet<clsWorkFollowLevel> WorkFollowLevels { get; set; }
    public DbSet<clsWorkFollowActiveDeActiveDate> WorkFollowActiveDeActiveDates { get; set; }
    public DbSet<clsMedia> Medias { get; set; }
    public DbSet<clsCategoryMedia> CategoryMedias { get; set; }
    public DbSet<clsProductMedia> ProductMedias { get; set; }
    public DbSet<clsProductModelMedia> ProductModelMedias { get; set; }
    public DbSet<clsUserInfoMedia> UserInfoMedias { get; set; }
    //public DbSet<clsProductModelSellFactorPropertySubProperty> ProductModelSellFactorPropertySubProperties { get; set; }
    public DbSet<clsSellFactorDocsMedia> SellFactorDocses { get; set; }
    public DbSet<clsSellFactorPayingTypeMixedDocsMedia> SellFactorPayingTypeMixedDocses { get; set; }
    public DbSet<clsCustomerPlaceMedia> CustomerPlaceMedias { get; set; }
    public DbSet<clsSupplierCircularMedia> SupplierCircularMedias { get; set; }
    public DbSet<clsProductGuild> ProductGuilds { get; set; }
    public DbSet<clsUserMoreInfo> UserMoreInfos { get; set; }
    public DbSet<clsVisitorExtraFactor> VisitorExtraFactors { get; set; }
    public DbSet<clsUserBascketFavoriteStore> UserBascketFavoriteStores { get; set; }
    public DbSet<clsBascketFavoriteStoreProductModels> BascketFavoriteStoreProductModelses { get; set; }
    public DbSet<clsProductModelStock> ProductModelStocks { get; set; }
    public DbSet<clsProductModelStockPropertySubProperty> ProductModelStockPropertySubProperties { get; set; }
    public DbSet<clsProductModelStockHistory> ProductModelStockHistories { get; set; }
    public DbSet<clsUserInfoSocialNumber> UserInfoSocialNumbers { get; set; }
    public DbSet<clsBank> Banks { get; set; }
    public DbSet<clsBranchBank> BranchBanks { get; set; }
    public DbSet<clsBankAccount> BankAccounts { get; set; }
    public DbSet<clsChequeBook> ChequeBooks { get; set; }
    public DbSet<clsChequePaper> ChequePapers { get; set; }
    public DbSet<clsDocumentDetailsRequiredDetailedValue> DocumentDetailsRequiredDetailedValues { get; set; }
    public DbSet<clsStorehouseReceiptChequePaper> StorehouseReceiptChequePapers { get; set; }
    public DbSet<clsStoreHouseReceiptPayingTypeMixedChequePaper> StoreHouseReceiptPayingTypeMixedChequePapers { get; set; }
    public DbSet<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadStoreHouseReceiptPayingTypeMixeds { get; set; }
    public DbSet<clsAccountingHeadSellFactorPayingTypeMixed> AccountingHeadSellFactorPayingTypeMixeds { get; set; }
    public DbSet<clsUserInfoOtherCallNumbers> UserInfoOtherCallNumberses { get; set; }
    public DbSet<clsUserMoreInfoCustomerForApp> UserMoreInfoCustomerForApps { get; set; }
    public DbSet<clsCustomerPlaceInfoOtherCallNumbers> CustomerPlaceInfoOtherCallNumberses { get; set; }
    public DbSet<clsUserInfoTemp> UserInfoTemps { get; set; }
    public DbSet<clsMenu> Menus { get; set; }
    public DbSet<clsMenuPropertySubProperty> MenuPropertySubPropertys { get; set; }
    public DbSet<clsUserAddress> UserAddresses { get; set; }
    public DbSet<clsProductModelStockStoreSellPriceHistory> ProductModelStockStoreSellPriceHistories { get; set; }        
    public DbSet<clsProductModelOffInDate> ProductModelOffInDates { get; set; }        
    public DbSet<clsProductModelOffInDateDetailsGift> ProductModelOffInDateDetailsGifts { get; set; }
    public DbSet<clsProductModelOffInDateDetailsGiftValues> ProductModelOffInDateDetailsGiftValues { get; set; }
    public DbSet<clsProductModelOffInDateDetailsOff> ProductModelOffInDateDetailsOffs { get; set; }   
    public DbSet<clsProductModelTranslate> ProductModelTranslates { get; set; }   
    public DbSet<clsProductTranslate> ProductTranslates { get; set; }   
    public DbSet<clsUserToken> MyUserTokens { get; set; }   
    public DbSet<clsBrand> Brands { get; set; }   
    public DbSet<clsBrandMedia> BrandMedias { get; set; }
    public DbSet<clsGuildMedia> GuildMedias { get; set; }
    public DbSet<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
    public DbSet<clsSellFactorDocsMedia> SellFactorDocsMedias { get; set; }
    public DbSet<clsStoreHouseReceiptPayingTypeMixedDocsMedia> StoreHouseReceiptPayingTypeMixedDocsMedias { get; set; }
    public DbSet<clsSellFactorPayingTypeMixedDocsMedia> SellFactorPayingTypeMixedDocsMedias { get; set; }
    public DbSet<clsCategoryTranslate> CategoryTranslates { get; set; }
    public DbSet<clsBaseInfoTranslate> BaseInfoTranslates { get; set; }   
    public DbSet<clsBaseInfoTypeTranslate> BaseInfoTypeTranslates { get; set; }   
    public DbSet<clsPropertyTranslate> PropertyTranslates { get; set; }   
    public DbSet<clsSubPropertyTranslate> SubPropertyTranslates { get; set; }   
    public DbSet<clsTabsContent> TabsContents { get; set; }   
    public DbSet<clsBrandTranslate> BrandTranslates { get; set; }   
    public DbSet<clsMenuTranslate> MenuTranslates { get; set; }   
    public DbSet<clsGuildsTranslate> GuildsTranslates { get; set; }   
    public DbSet<clsStorehouseTranslate> StorehouseTranslates { get; set; }   
    public DbSet<clsUserGroupTranslate> UserGroupTranslates { get; set; }
    public DbSet<clsUserTokenJWT> UserTokenJwts { get; set; }
    public DbSet<clsProvinceCityTranslate> ProvinceCityTranslates { get; set; }
    public DbSet<clsAreaTranslate> AreaTranslates { get; set; }
    public DbSet<clsUserOrderAddress> UserOrderAddresss { get; set; }
    public DbSet<clsCategoryGuild> CategoriesGuilds { get; set; }
    public DbSet<clsAccountingHeadTranslate> AccountingHeadTranslates { get; set; }
    public DbSet<clsFinancialYear> FinancialYears { get; set; }
    public DbSet<clsCircular> Circulars { get; set; }
    public DbSet<clsCircularStep> CircularSteps { get; set; }
    public DbSet<clsCircularStepHistory> CircularStepHistories { get; set; }
    public DbSet<clsCircularStepPrize> CircularStepPrizes { get; set; }
    public DbSet<clsCircularPropertySubProperty> CircularPropertySubProperties { get; set; }
    public DbSet<clsOutOfFinancialYear> OutOfFinancialYear { get; set; }
    public DbSet<clsVisitorTarget> VisitorTargets { get; set; }
    public DbSet<clsVisitorTargetHistory> VisitorTargetHistories { get; set; }
    public DbSet<clsVisitorTargetProduct> VisitorTargetProducts { get; set; }
    public DbSet<clsVisitorTargetProductHistory> VisitorTargetProductHistories { get; set; }
    public DbSet<clsVisitorTargetProductDetail> VisitorTargetProductDetails { get; set; }
    public DbSet<clsVisitorDailyPlan> VisitorDailyPlans { get; set; }
    public DbSet<clsVisitor> Visitors { get; set; }
    public DbSet<clsVisitorGuild> VisitorGuilds { get; set; }
    public DbSet<clsHoliday> Holidays { get; set; }

    #region Supplier
    public DbSet<clsSupplierCircular> SupplierCirculars { get; set; }
    public DbSet<clsSupplierCorrespondence> SupplierCorrespondences { get; set; }
    public DbSet<clsSupplierCorrespondenceMedia> SupplierCorrespondenceMedias { get; set; }
    public DbSet<clsSupplierInfoAddresses> SupplierInfoAddressess { get; set; }
    public DbSet<clsSupplierInfos> SupplierInfoses { get; set; }
    #endregion
    #region Visitor plan

    public DbSet<clsVisitorBasePlan> VisitorBasePlans { get; set; }
    public DbSet<clsVisitorBasePlanRoute> VisitorBasePlanRoutes { get; set; }
    public DbSet<clsVisitorBasePlaneCustomGuildAndCategory> VisitorBasePlaneCustomGuildsAndCategories { get; set; }
    public DbSet<clsVisitorBasePlanRouteCustomGuildAndCategory> VisitorBasePlanRouteCustomGuildsAndCategories { get; set; }

    #endregion

    public DbSet<clsSellFactorChequePaper> SellFactorChequePapers { get; set; }
    public DbSet<clsSellFactorPayingTypeMixedChequePaper> SellFactorPayingTypeMixedChequePapers { get; set; }
    public DbSet<UserLogin> UserLoginss { get; set; }
    public DbSet<clsCustomerPlaceInfoGuild> CustomerPlaceInfoGuilds { get; set; }
    public DbSet<clsCommissionGrade> CommissionGrades { get; set; }
    public DbSet<clsCommissionGradeHistory> CommissionGradeHistories { get; set; }
    public DbSet<clsProductTargetCoverageCoefficient> ProductTargetCoverageCoefficients { get; set; }
    public DbSet<clsProductTargetCoverageCoefficientHistory> ProductTargetCoverageCoefficientHistories { get; set; }
    public DbSet<clsOutgoingRemittance> OutgoingRemittances { get; set; }
    public DbSet<clsOutgoingRemittanceFactor> OutgoingRemittancesFactors { get; set; }
    public DbSet<clsRegistrationByMobile> RegistrationByMobile { get; set; }
    public DbSet<clsInvoiceDraft> InvoiceDrafts { get; set; }
    public DbSet<clsInvoiceDraftProduct> InvoiceDraftProducts { get; set; }
    public DbSet<clsSendDebtSmsLog> SendDebtSmsLogs { get; set; }
    public DbSet<clsCustomerPlaceInvoiceDraft> CustomerPlaceInvoiceDrafts { get; set; }
    public DbSet<clsCustomerPlaceInvoiceDraftProduct> CustomerPlaceInvoiceDraftProducts { get; set; }
    public DbSet<clsProductModelStockGiftSellFactor> ProductModelStockGiftSellFactor { get; set; }
    public DbSet<clsCurrencyConversionRate> CurrencyConversionRates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ModelCreating(modelBuilder);
        //SeedData(modelBuilder);
        modelBuilder.SetGlobalFilterForIsDeleted();
        ApplyQueryFilter(modelBuilder);
    }
    private void ModelCreating(ModelBuilder modelBuilder)
    {
        clsModelCreating modelCreating = new clsModelCreating();
        modelCreating.ModelCreating(modelBuilder);
    }
    private void SeedData(ModelBuilder modelBuilder)
    {
        clsSeedData seedData = new clsSeedData();
        seedData.SeedData(modelBuilder);

    }
    private void ApplyQueryFilter(ModelBuilder modelBuilder)
    {
        clsQueryFilter queryFilter = new clsQueryFilter();
        queryFilter.QueryFilter(modelBuilder);
    }
}