using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;

public interface IGetGenerateCodeForSellFactorInsertService
{
    ResultDto<ResultGetGenerateCodeForSellFactorDto> GetGenerateCodeForSellFactorInsert();
}