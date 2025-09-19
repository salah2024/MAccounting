using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllPayingTypeForSellFactorInsert;

public interface IGetAllPayingTypeForSellFactorInsertService
{
    ResultDto<List<ResultGetAllPayingTypeForSellFactorInsertDto>> GetAllPayingTypeForSellFactorInsert(ResultGetTokenDto resultGetTokenDto);
}