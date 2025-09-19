using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.AccountingHeadCostCenter.AccountingHeadCostCenterSelectedCostCenterGroup;
using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Cost;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Accounting.Domain.Entities.Store.Menu;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.ToolsOnForm;
using Accounting.Domain.Entities.UserManager;
using Accounting.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.Distribute;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Supplier;

namespace Accounting.Persistence.Context;

public class clsModelCreating
{
    public void ModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder
            .Entity<clsDocumentDetails>()
            .HasOne<clsDocument>(e => e.Document)
            .WithMany(e => e.DocumentDetailses)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactor>()
            .HasOne<clsBaseInfo>(e => e.SellFactorType)
            .WithMany(e => e.SellFactors)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactor>()
            .HasOne<clsBaseInfo>(e => e.OffOnSellFactorType)
            .WithMany(e => e.SellFactorOffTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactor>()
            .HasOne<clsUserInfo>(e => e.UserBuyer)
            .WithMany(e => e.SellFactors)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder
            .Entity<clsSellFactor>()
            .HasOne<clsBaseInfo>(e => e.SellFactorPayingType)
            .WithMany(e => e.SellFactors1)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsRoleTaskFunctionsRelatedToTask>()
            .HasOne<clsRoleTask>(e => e.RoleTask)
            .WithMany(e => e.RoleTaskFunctionsRelatedToTasks)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsFunctionsRelatedToTask>()
            .HasOne<clsBaseInfo>(e => e.BaseInfoToolsOnForm)
            .WithMany(e => e.FunctionsRelatedToTasks)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsCategoryOffCommission>()
            .HasOne<clsBaseInfo>(e => e.BaseInfoValueType)
            .WithMany(e => e.CategoryOffCommissions)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsVisitorBasePlanRoute>()
            .HasOne<clsVisitorBasePlan>(e => e.VisitorBasePlan)
            .WithMany(e => e.Routes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsVisitorBasePlanRoute>()
            .HasOne<clsProvinceCity>(e => e.Country)
            .WithMany(e => e.VisitorBasePlanDetailsCountry)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsVisitorBasePlanRoute>()
            .HasOne<clsProvinceCity>(e => e.Province)
            .WithMany(e => e.VisitorBasePlanDetailsProvince)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsVisitorBasePlanRoute>()
            .HasOne<clsProvinceCity>(e => e.City)
            .WithMany(e => e.VisitorBasePlanDetailsCity)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceipt>()
            .HasOne<clsBaseInfo>(e => e.OffOnStoreHouseReceiptType)
            .WithMany(e => e.StoreHouseReceipts)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceipt>()
            .HasOne<clsBaseInfo>(e => e.StoreHouseReceiptPayingType)
            .WithMany(e => e.StoreHouseReceipts1)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceipt>()
            .HasOne<clsBaseInfo>(e => e.StoreHouseReceiptType)
            .WithMany(e => e.StoreHouseReceipts2)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder
            .Entity<clsUserInfoMedia>()
            .HasOne<clsUserInfo>(e => e.UserInfo)
            .WithMany(e => e.UserInfoMedias)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsCustomerPlaceInfo>()
            .HasOne<clsUserInfo>(e => e.UserInfo)
            .WithMany(e => e.CustomerPlaceInfos)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsAccountingHeadCostCenterSelectedCostCenterGroup>()
            .HasOne<clsCostCenter>(e => e.CostCenter)
            .WithMany(e => e.AccountingHeadCostCenterSelectedCostCenterGroups)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsProductModelOffCommission>()
            .HasOne<clsBaseInfo>(e => e.BaseInfoValueType)
            .WithMany(e => e.ProductModelOffCommissions)
            .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder
        //    .Entity<clsDocumentDetailsOtherCurrency>()
        //    .HasOne<clsDocumentDetails>(e => e.DocumentDetails)
        //    .WithOne(e => e.DocumentDetailsOtherCurrencys)
        //    .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsProductModelStockSellFactor>()
            .HasOne<clsSellFactor>(e => e.SellFactor)
            .WithMany(e => e.ProductModelSellFactors)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsProductModelStockSellFactor>()
            .HasOne<clsBaseInfo>(e => e.VisitorPoorsantType)
            .WithMany(e => e.ProductModelSellFactors)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactorDocsMedia>()
            .HasOne<clsSellFactor>(e => e.SellFactor)
            .WithMany(e => e.SellFactorDocsMedias)
            .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder
        //    .Entity<clsSellFactorOtherCurrency>()
        //    .HasOne<clsSellFactor>(e => e.SellFactor)
        //    .WithOne(e => e.SellFactorOtherCurrencies)
        //    .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactorPayingTypeMixed>()
            .HasOne<clsSellFactor>(e => e.SellFactor)
            .WithMany(e => e.SellFactorPayingTypeMixeds)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactorRequesterReceiver>()
            .HasOne<clsUserInfo>(e => e.UserReceiver)
            .WithMany(e => e.SellFactorRequesterReceivers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactorRequesterReceiver>()
            .HasOne<clsUserInfo>(e => e.UserRequester)
            .WithMany(e => e.SellFactorRequesterReceivers1)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactor>()
            .HasOne<clsUserInfo>(e => e.Visitor)
            .WithMany(e => e.SellFactorVisitors)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsAccountingHeadStoreHouseReceipt>()
            .HasOne<clsStoreHouseReceipt>(e => e.StoreHouseReceipt)
            .WithMany(e => e.AccountingHeadStoreHouseReceipts)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsProductModelStoreHouseReceipt>()
            .HasOne<clsStoreHouseReceipt>(e => e.StoreHouseReceipt)
            .WithMany(e => e.ProductModelStoreHouseReceipts)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceiptDocsMedia>()
            .HasOne<clsStoreHouseReceipt>(e => e.StoreHouseReceipt)
            .WithMany(e => e.StoreHouseReceiptDocsMedias)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceiptOtherCurrency>()
            .HasOne<clsStoreHouseReceipt>(e => e.storeHouseReceipt)
            .WithMany(e => e.StoreHouseReceiptOtherCurrencies)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceiptPayingTypeMixed>()
            .HasOne<clsStoreHouseReceipt>(e => e.StoreHouseReceipt)
            .WithMany(e => e.StoreHouseReceiptPayingTypeMixeds)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactorPayingTypeMixedDocsMedia>()
            .HasOne<clsSellFactorPayingTypeMixed>(e => e.SellFactorPayingTypeMixed)
            .WithMany(e => e.SellFactorPayingTypeMixedDocses)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsProductModelStoreHouseReceiptValues>()
            .HasOne<clsProductModelStoreHouseReceipt>(e => e.ProductModelStoreHouseReceipt)
            .WithMany(e => e.ProductModelStoreHouseReceiptValueses)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellPricesProductModelStock>()
            .HasOne<clsBaseInfo>(e => e.RangesSellPrice)
            .WithMany(e => e.SellPricesProductModels)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellPricesProductModelStock>()
            .HasOne<clsProductModelStock>(e => e.ProductModelStock)
            .WithMany(e => e.SellPricesProductModelStocks)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsStoreHouseReceiptPayingTypeMixedDocsMedia>()
            .HasOne<clsStoreHouseReceiptPayingTypeMixed>(e => e.StoreHouseReceiptPayingTypeMixed)
            .WithMany(e => e.StoreHouseReceiptPayingTypeMixedDocsMedias)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder
            .Entity<clsSellFactor>()
            .HasOne<clsBaseInfo>(e => e.SourceRequest)
            .WithMany(e => e.SellFactorsSourceRequest)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsReceiveAddress>()
            .HasOne<clsRoute>(e => e.Route)
            .WithMany(e => e.SellFactor)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsReceiveAddress>()
            .HasOne<clsProvinceCity>(e => e.ProvinceCity)
            .WithMany(e => e.SellFactor)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsUserInfoSocialNumber>()
            .HasOne<clsUserInfo>(e => e.UserInfo)
            .WithMany(e => e.UserInfoSocialNumbers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsUserInfoSocialNumber>()
            .HasOne<clsBaseInfo>(e => e.SocialType)
            .WithMany(e => e.UserInfoSocialNumbers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsAccountingHeadStoreHouseReceiptPayingTypeMixed>()
            .HasOne<clsStoreHouseReceiptPayingTypeMixed>(e => e.StoreHouseReceiptPayingTypeMixed)
            .WithMany(e => e.AccountingHeadStoreHouseReceiptPayingTypeMixeds)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsChequeBook>()
            .HasOne<clsBaseInfo>(e => e.ChequeType)
            .WithMany(e => e.ChequeBooks)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsChequePaper>()
            .HasOne<clsChequeBook>(e => e.ChequeBook)
            .WithMany(e => e.ChequePapers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStorehouseReceiptChequePaper>()
            .HasOne<clsChequePaper>(e => e.ChequePaper)
            .WithMany(e => e.StorehouseReceiptChequePapers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptPayingTypeMixedChequePaper>()
            .HasOne<clsChequePaper>(e => e.ChequePaper)
            .WithMany(e => e.StoreHouseReceiptPayingTypeMixedChequePapers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsCustomerPlaceInfo>()
            .HasOne<clsBaseInfo>(e => e.OwnershipType)
            .WithMany(e => e.CustomerPlaceInfos)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsMenu>()
            .HasOne<clsMenu>(e => e.Menu)
            .WithMany(e => e.Menus)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsBascketFavoriteStoreProductModels>()
            .HasOne<clsProductModelStock>(e => e.ProductModelStock)
            .WithMany(e => e.BascketFavoriteStoreProducts)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelOffInDate>()
            .HasOne<clsBaseInfo>(e => e.Unit)
            .WithMany(e => e.ProductModelOffInDates)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelOffInDateDetailsOff>()
            .HasOne<clsBaseInfo>(e => e.OffType)
            .WithMany(e => e.ProductModelStockOffInDateDetailsOffs)
            .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder.Entity<clsWorkFollowEventState>()
        //    .HasOne<clsWorkFollowEvent>(e => e.WorkFollowEvent)
        //    .WithMany(e => e.WorkFollowEventStates)
        //    .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<clsProductModelOffInDateDetailsGiftValues>()
            .HasOne<clsBaseInfo>(e => e.Unit)
            .WithMany(e => e.ProductModelOffInDateDetailsGiftValues)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsBaseInfoTranslate>()
            .HasOne<clsBaseInfo>(e => e.BaseInfo)
            .WithMany(e => e.BaseInfoTranslates)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsBaseInfoTypeTranslate>()
            .HasOne<clsBaseInfoType>(e => e.BaseInfoType)
            .WithMany(e => e.BaseInfoTypeTranslates)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsDocumentDetailsChequePaperReceived>()
            .HasOne<clsUserInfo>(e => e.UserInfo)
            .WithMany(e => e.DocumentDetailsChequePaperReceiveds)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelOffInDateDetailsGiftValues>()
            .HasOne<clsProductModelOffInDateDetailsGift>(e => e.ProductModelOffInDateDetailsGift)
            .WithMany(e => e.ProductModelOffInDateDetailsGiftValues)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsMenuTranslate>()
            .HasOne<clsBaseInfo>(e => e.Language)
            .WithMany(e => e.MenuTranslates)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsUserInfoOtherCallNumbers>()
            .HasOne<clsBaseInfo>(e => e.Post)
            .WithMany(e => e.UserInfoOtherCallNumberses)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsAccountingHeadSellFactorPayingTypeMixed>()
            .HasOne<clsSellFactorPayingTypeMixed>(e => e.SellFactorPayingTypeMixed)
            .WithMany(e => e.AccountingHeadSellFactorPayingTypeMixeds)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorPayingTypeMixedChequePaper>()
            .HasOne<clsUserInfo>(e => e.UserInfo)
            .WithMany(e => e.SellFactorPayingTypeMixedChequePapers)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsAccountingHeadTranslate>()
            .HasOne<clsBaseInfo>(e => e.Language)
            .WithMany(e => e.AccountingHeadTranslates)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsCustomerPlaceInfoClass>()
            .HasOne<clsBaseInfo>(e => e.Class)
            .WithMany(e => e.CustomerPlaceInfoCalsses)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsDocumentHistory>()
            .HasOne<clsBaseInfo>(e => e.BaseInfo)
            .WithMany(e => e.DocumentHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsDocumentOtherCurrency>()
            .HasOne<clsDocument>(e => e.Document)
            .WithMany(e => e.DocumentOtherCurrencies)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelStoreHouseReceipt>()
            .HasOne<clsBaseInfo>(e => e.TaxAndTollType)
            .WithMany(e => e.TaxAndTollTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsDocumentDetailsHistory>()
            .HasOne<clsDocument>(e => e.Document)
            .WithMany(e => e.DocumentDetailsHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsDocumentDetailsHistory>()
            .HasOne<clsDocumentDetails>(e => e.DocumentDetails)
            .WithMany(e => e.DocumentDetailsHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsDocumentHistoryDocumentDetailsReview>()
            .HasOne<clsDocumentHistory>(e => e.DocumentHistory)
            .WithMany(e => e.DocumentHistoryDocumentDetailsReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelStoreHouseReceiptHistory>()
            .HasOne<clsProductModelStoreHouseReceipt>(e => e.ProductModelStoreHouseReceipt)
            .WithMany(e => e.ProductModelStoreHouseReceiptHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistory>()
            .HasOne<clsStoreHouseReceipt>(e => e.StoreHouseReceipt)
            .WithMany(e => e.StoreHouseReceiptHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelStockSellFactorHistory>()
            .HasOne<clsProductModelStockSellFactor>(e => e.productModelStockSellFactor)
            .WithMany(e => e.ProductModelStockSellFactorHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistory>()
            .HasOne<clsSellFactor>(e => e.sellFactor)
            .WithMany(e => e.SellFactorHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistoryProductModelSHRReview>()
            .HasOne<clsStoreHouseReceiptHistory>(e => e.storeHouseReceiptHistory)
            .WithMany(e => e.StoreHouseReceiptHistoryProductModelSHRReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistoryProductModelSHRReview>()
            .HasOne<clsStoreHouseReceiptHistory>(e => e.storeHouseReceiptHistory)
            .WithMany(e => e.StoreHouseReceiptHistoryProductModelSHRReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistoryProductModelStockSellFactorReview>()
            .HasOne<clsSellFactorHistory>(e => e.SellFactorHistory)
            .WithMany(e => e.SellFactorHistoryProductModelStockSellFactorReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelStockSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.VisitorPoorsantType)
            .WithMany(e => e.ProductModelStockSellFactorHistoryVisitorPoorsants)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModelStockSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.OffType)
            .WithMany(e => e.ProductModelStockSellFactorHistoryOffTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.OffOnSellFactorType)
            .WithMany(e => e.SellFactorHistoryOffTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.carryPriceType)
            .WithMany(e => e.SellFactorHistoryCarryPriceTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.SellFactorType)
            .WithMany(e => e.SellFactorTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.SellFactorPayingType)
            .WithMany(e => e.SellFactorPayingTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistory>()
            .HasOne<clsBaseInfo>(e => e.OffOnStoreHouseReceiptType)
            .WithMany(e => e.StoreHouseReceiptHistoryOffTypes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistory>()
            .HasOne<clsBaseInfo>(e => e.StoreHouseReceiptPayingType)
            .WithMany(e => e.StoreHouseReceiptHistoryPayingType)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistory>()
            .HasOne<clsBaseInfo>(e => e.carryPriceType)
            .WithMany(e => e.StoreHouseReceiptHistorycarryPriceType)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistory>()
            .HasOne<clsBaseInfo>(e => e.StoreHouseReceiptType)
            .WithMany(e => e.StoreHouseReceiptHistoryReceiptType)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorChequePaperHistory>()
            .HasOne<clsSellFactorChequePaper>(e => e.SellFactorChequePaper)
            .WithMany(e => e.sellFactorChequePaperHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorPayingTypeMixedChequePaperHistory>()
            .HasOne<clsSellFactorPayingTypeMixedChequePaper>(e => e.SellFactorPayingTypeMixedChequePaper)
            .WithMany(e => e.sellFactorPayingTypeMixedChequePaperHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStorehouseReceiptChequePaperHistory>()
            .HasOne<clsStorehouseReceiptChequePaper>(e => e.StorehouseReceiptChequePaper)
            .WithMany(e => e.storehouseReceiptChequePaperHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptPayingTypeMixedChequePaperHistory>()
            .HasOne<clsStoreHouseReceiptPayingTypeMixedChequePaper>(e => e.StoreHouseReceiptPayingTypeMixedChequePaper)
            .WithMany(e => e.storeHouseReceiptPayingTypeMixedChequePaperHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistoryChequePaperReview>()
            .HasOne<clsSellFactorHistory>(e => e.sellFactorHistory)
            .WithMany(e => e.SellFactorHistoryChequePaperReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistoryPayingTypeMixedChequePaperReview>()
            .HasOne<clsSellFactorHistory>(e => e.SellFactorHistory)
            .WithMany(e => e.SellFactorHistoryPayingTypeMixedChequePaperReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistoryChequePaperReview>()
            .HasOne<clsStoreHouseReceiptHistory>(e => e.storeHouseReceiptHistory)
            .WithMany(e => e.StoreHouseReceiptHistoryChequePaperReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview>()
            .HasOne<clsStoreHouseReceiptHistory>(e => e.storeHouseReceiptHistory)
            .WithMany(e => e.StoreHouseReceiptHistoryPayingTypeMixedChequePaperReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSupplierCircularMedia>()
            .HasOne<clsSupplierCircular>(e => e.SupplierCircular)
            .WithMany(e => e.supplierCircularMedias)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSupplierCorrespondenceMedia>()
            .HasOne<clsSupplierCorrespondence>(e => e.SupplierCorrespondence)
            .WithMany(e => e.supplierCorrespondenceMedias)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview>()
            .HasOne<clsSellFactorReturnHistory>(e => e.SellFactorReturnHistory)
            .WithMany(e => e.SellFactorReturnHistoryProductModelStockSellFactorReturnReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview>()
            .HasOne<clsStoreHouseReceiptReturnHistory>(e => e.StoreHouseReceiptReturnHistory)
            .WithMany(e => e.StoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReviews)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactor>()
            .HasOne<clsBaseInfo>(e => e.OffTypeSellFactorOnCircular)
            .WithMany(e => e.OffTypeSellFactorOnCirculars)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsProductModel>()
            .HasOne<clsBaseInfo>(e => e.ProfitRateType)
            .WithMany(e => e.ProductModelProfitRateType)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsSellFactorHistory>()
            .HasOne<clsBaseInfo>(e => e.OffTypeSellFactorOnCircular)
            .WithMany(e => e.OffTypeSellFactorOnCircularHistories)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<clsCategoryGuild>().HasKey(x => new { x.GuildId, x.CategoryId });

        modelBuilder.Entity<UserLogin>()
            .HasKey(x => new { x.ProviderKey, x.LoginProvider });
        modelBuilder.Entity<UserToken>()
            .HasKey(x => new { x.UserId, x.LoginProvider, x.Value });
        modelBuilder.Entity<clsUserInRole>()
            .HasKey(x => new { x.ID });
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(UserLoginConfiguration).Assembly);

        modelBuilder.Entity<clsDocument>().HasIndex(x => x.Number).IsUnique().HasFilter("[IsDeleted]=0");
        modelBuilder.Entity<clsBaseInfoType>().HasIndex(b => b.Name).IsUnique().HasName("BaseInfoTypeNameIndex");
        modelBuilder.Entity<clsUserInfo>().HasIndex(x => x.PhoneNumber).IsUnique().HasName("PhoneNumberIndex");
        modelBuilder.Entity<clsCustomerPlaceInfoGuild>().HasIndex(x => new { x.GuildId, x.CustomerPlaceInfoId }).IsUnique().HasName("CustomerPlaceInfoGuildIndex").HasFilter("[IsDeleted] = 0");
        modelBuilder.Entity<clsCustomerPlaceInfoClass>().HasIndex(x => new { x.ClassId, x.CustomerPlaceInfoId }).IsUnique().HasName("ClassAndCustomerPlaceInfoNameIndex").HasFilter("[IsActive] = 1");
        modelBuilder.Entity<clsBaseInfo>().HasMany(b => b.ChequeBooks).WithOne(p => p.ChequeType).IsRequired(false);
        modelBuilder.Entity<clsDocumentDetails>().HasMany(b => b.DocumentDetailsFileMedias).WithOne(p => p.DocumentDetails).IsRequired(false);
        modelBuilder.Entity<clsBaseInfo>().HasMany(b => b.DocumentDetailsOtherCurrencys).WithOne(p => p.CurrencyType).IsRequired(false);
        modelBuilder.Entity<clsProductModelStock>().HasMany(b => b.ProductModelStockStoreSellPriceHistories).WithOne(p => p.ProductModelStock).IsRequired(false);
        modelBuilder.Entity<clsRoute>().HasMany(b => b.StoreUserAddress).WithOne(p => p.Route).IsRequired(false);
        modelBuilder.Entity<clsStoreHouseReceiptPayingTypeMixed>().HasMany(b => b.StoreHouseReceiptPayingTypeMixedChequePapers).WithOne(p => p.StoreHouseReceiptPayingTypeMixed).IsRequired(false);
        modelBuilder.Entity<clsStoreHouseReceipt>().HasMany(b => b.StorehouseReceiptChequePapers).WithOne(p => p.StoreHouseReceipt).IsRequired(false);
        modelBuilder.Entity<clsFunctionsRelatedToTask>().HasMany(b => b.RoleTaskFunctionsRelatedToTasks).WithOne(p => p.FunctionsRelatedToTask).IsRequired(false);
        modelBuilder.Entity<clsBaseInfo>().HasMany(b => b.RoleTaskReadWrites).WithOne(p => p.BaseInfo).IsRequired(false);
        modelBuilder.Entity<clsUserInfo>().HasMany(b => b.UserMoreInfos).WithOne(p => p.UserInfo).IsRequired(false);
        modelBuilder.Entity<clsAccountingHead>().HasMany(b => b.AccountingHeadUserGroup).WithOne(p => p.AccountingHead).IsRequired(false);
        modelBuilder.Entity<clsBaseInfo>().HasMany(b => b.BankAccounts).WithOne(p => p.AccountType).IsRequired(false);
        modelBuilder.Entity<clsBaseInfo>().HasMany(b => b.ChequePapers).WithOne(p => p.Status).IsRequired(false);
        modelBuilder.Entity<clsDocumentDetails>().HasMany(b => b.DocumentDetailsOtherCurrencies).WithOne(p => p.DocumentDetails).IsRequired(false);
        modelBuilder.Entity<clsUserInfo>().HasMany(b => b.UserAddress).WithOne(p => p.UserInfo).IsRequired(false);
        modelBuilder.Entity<clsRoleTask>().HasMany(b => b.RoleTaskFunctionsRelatedToTasks).WithOne(p => p.RoleTask).IsRequired(false);
    }
}