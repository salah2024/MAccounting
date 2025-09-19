using Accounting.Application.Services.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllGuildsForCustomer;

public interface IGetAllGuildsForCustomerService
{
    ResultDto<List<ResultAllGuildsForCustomerDto>> GetAllGuildsForCustomer(ResultGetTokenDto reqFrm);
}