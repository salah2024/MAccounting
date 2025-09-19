using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllUserGroupForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllUserGroupForCustomer;

public interface IGetAllUserGroupForCustomerIraqService
{
    ResultDto<List<ResultGetAllUserGroupForCustomerIraqDto>> GetAllUserGroupForCustomerIraq();
}