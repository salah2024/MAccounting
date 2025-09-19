using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGroups;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerGroups;

public interface IGetCustomerGroupsIraqService
{
    ResultDto<List<ResultCustomerGroupsIraqDto>> GetCustomerGroupsIraq(RequestCustomerGroupsIraqDto Request, ResultGetTokenDto reqFrm);
}