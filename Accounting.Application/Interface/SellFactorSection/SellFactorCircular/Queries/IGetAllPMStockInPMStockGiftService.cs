using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetAllPMStockInPMStockGift;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;

public interface IGetAllPMStockInPMStockGiftService
{
    Task<ResultDto<List<ResultGetAllPMStockInPMStockGiftDto>>> GetAllPMStockInPMStockGift(RequestGetAllPMStockInPMStockGiftDto request);
}
