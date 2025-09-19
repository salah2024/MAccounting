using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;



public interface IGetAlluserForRequesterAndReciverForInsertNewSellFactorService
{
    ResultDto<List<ResultGetAlluserForRequesterAndReciverForInsertNewSellFactorDto>>
        GetAlluserForRequesterAndReciverForInsertNewSellFactor();
}