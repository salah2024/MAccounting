using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerWithId;

public interface IGetCustomerWithIdIraqService
{
    ResultDto<ResultGetCustomerWithIdIraqDto> GetCustomerWithIdIraq(RequestGetCustomerWithIdIraqDto Request);
}