using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerGroups;

public interface IGetCustomerGroupsService
{
    ResultDto<List<ResultCustomerGroupsDto>> GetCustomerGroups(RequestCustomerGroupsDto Request, ResultGetTokenDto reqFrm);
}