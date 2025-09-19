using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllVisitorForSellFactorInsert;

public interface IGetAllVisitorForSellFactorInsertService
{
    ResultDto<List<ResultGetAllVisitorForSellFactorInsertDto>> GetAllVisitorForSellFactorInsert();
}