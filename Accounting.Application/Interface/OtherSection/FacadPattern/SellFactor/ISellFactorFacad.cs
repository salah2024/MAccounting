using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.DeleteSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.UpdateSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.CheckForNotConfirmedFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAccountingHeadDefaultForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactorWithFilter;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeMixedForInsertSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllUserRequesterWithUserGroupForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllUsersWithUserGroupForSellFactor;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorType;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;

public interface ISellFactorFacad
{
    IGetGenerateCodeForSellFactorInsertService getGenerateCodeForSellFactorInsertService { get; }
    IGetAllCurrencyForInsertNewSellFactorService GetAllCurrencyForInsertNewSellFactor { get; }
    IGetAllPayingTypeMixedForInsertSellFactorService GetAllPayingTypeMixedForInsertSellFactor { get; }
    IGetAllVisitorForSellFactorInsertService GetAllVisitorForSellFactorInsertService { get; }
    IGetAlluserForRequesterAndReciverForInsertNewSellFactorService GetGetAlluserForRequesterAndReciverForInsertNewSellFactor { get; }
    IGetAllCustomerForSellFactorInsertService GetGetAllCustomerForSellFactorInsertService { get; }
    IGetAllOffTypeForSellFactorInsertService AllOffTypeForSellFactorInsertService { get; }
    IGetAllPayingTypeForSellFactorInsertService GetAllPayingTypeForSellFactorInsertService { get; }
    IGetAllSellFactorService getAllSellFactorService { get; }
    //IInsertNewSellFactorService insertNewSellFactorService { get; }
    IGetAllUsersWithUserGroupForSellFactorService getAllUsersWithUserGroupForSellFactorService { get; }
    IGetSellFactorTypeService getSellFactorTypeService { get; }
    IGetAllUserRequesterWithUserGroupForSellFactorService getAllUserRequesterWithUserGroupForSellFactorService { get; }
    IConfirmSellFactorService confirmSellFactorService { get; }
    IConfirmSellFactorTempService confirmSellFactorTempService { get; }
    IGetAllAccountingHeadForSellFactorService getAllAccountingHeadForSellFactorService { get; }
    IGetAllAccountingHeadForSellFactorWithFilterService getAllAccountingHeadForSellFactorWithFilterService { get; }
    IGetAccountingHeadDefaultForSellFactorService getAccountingHeadDefaultForSellFactorService { get; }
    IGetBanksForSellFactorChequesService getBanksForSellFactorChequesService { get; }
    IDeleteSellFactorService deleteSellFactorService { get; }
    IUpdateSellFactorService updateSellFactorService { get; }
    IGetSellFactorWithIdService getSellFactorWithIdService { get; }
    IGetSellFactorWithDetailsService getSellFactorWithDetailsService { get; }
    IInsertNewSellFactorTempService insertNewSellFactorTempService { get; }
    IGetSellFactorCarryPriceTypeService getSellFactorCarryPriceTypeService { get; }
    IGetVisitorDailySalesService GetVisitorDailySalesService { get; }
    IGetConfirmedFactorsForOutgoingRemittanceService GetConfirmedFactorsForOutgoingRemittanceService { get; }
    ICheckForNotConfirmedFactorService CheckForNotConfirmedFactorService { get; }
    IModifyProductStockToMaxService ModifyProductStockToMaxService { get; }
    IGetUserInvoiceDraftCountService GetUserInvoiceDraftCountService { get; }
    IGetAllCustomerPlaceInfoWithUserInfoIdService getAllCustomerPlaceInfoWithUserInfoIdService { get; }
    IGetUserInvoiceDraftProductsService GetUserInvoiceDraftProductsService { get; }
    IGetIraqUserInvoiceDraftProductsService GetIraqUserInvoiceDraftProductsService { get; }
}