using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;

public interface IInsertNewSellFactorTempService
{
    Task<ResultDto<ResultInsertNewSellFactorTempDto>> InsertNewSellFactorTemp();
}