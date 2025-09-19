using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCustomerForSellFactorInsert;

public interface IGetAllCustomerForSellFactorInsertService
{
    ResultDto<List<ResultGetAllCustomerForSellFactorInsertDto>> GetAllCustomerForSellFactorInsert();
}