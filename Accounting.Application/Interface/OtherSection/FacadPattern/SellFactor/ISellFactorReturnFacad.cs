using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFWithSFRId;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllProductModelInSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturn;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;

public interface ISellFactorReturnFacad
{
    IGetAllSellFactorReturnService getAllSellFactorReturnService { get; }
    ISellFactorReturnConfirmService sellFactorReturnConfirmService { get; }
    IGetAllProductModelInSellFactorReturnService getAllProductModelInSellFactorReturnService { get; }
    ISellFactorReturnRejectService sellFactorReturnRejectService { get; }
    IGetAllSellFactorReturnWithSellFactorIdService getAllSellFactorReturnWithSellFactorIdService { get; }
    IGetAllPMInsertedInSFWithSFRIdService getAllPMInsertedInSFWithSFRIdService { get; }
    IDeleteSellFactorReturnService deleteSellFactorReturnService { get; }
}
