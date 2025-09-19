using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllOffTypeForSellFactorInsert;

public interface IGetAllOffTypeForSellFactorInsertService
{
    ResultDto<List<ResultGetAllOffTypeForSellFactorInsertDto>> GetAllOffTypeForSellFactorInsert(ResultGetTokenDto resultGetTokenDto);
}