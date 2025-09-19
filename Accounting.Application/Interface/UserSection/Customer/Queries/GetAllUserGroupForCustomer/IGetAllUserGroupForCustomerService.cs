using Accounting.Application.Services.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllUserGroupForCustomer;

public interface IGetAllUserGroupForCustomerService
{
    ResultDto<List<ResultGetAllUserGroupForCustomerDto>> GetAllUserGroupForCustomer(ResultGetTokenDto reqFrm);
}