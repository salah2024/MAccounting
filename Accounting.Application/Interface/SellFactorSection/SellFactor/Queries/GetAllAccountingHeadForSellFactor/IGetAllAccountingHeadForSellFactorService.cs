using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;

public interface IGetAllAccountingHeadForSellFactorService
{
    ResultDto<List<ResultGetAllAccountingHeadForSellFactorDto>> GetAllAccountingHeadForSellFactor();
}