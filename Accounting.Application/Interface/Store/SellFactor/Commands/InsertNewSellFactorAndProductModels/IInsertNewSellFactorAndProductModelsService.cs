using Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;
using Accounting.Application.Services.Store.SellFactor.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public interface IInsertNewSellFactorAndProductModelsService
{
    ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>
        InsertNewSellFactorAndProductModels(StoreInsertNewSellFactorAndProductModelsFrm request);
}