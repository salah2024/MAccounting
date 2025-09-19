using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands.InsertPMStockInPMStockGift;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Commands;

public interface IInsertPMStockInPMStockGiftService
{
    ResultDto<ResultInsertPMStockInPMStockGiftDto> InsertPMStockInPMStockGift(RequestInsertPMStockInPMStockGiftDto request);
}
