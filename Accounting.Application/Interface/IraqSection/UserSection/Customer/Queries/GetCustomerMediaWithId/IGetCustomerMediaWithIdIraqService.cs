using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithId;

public interface IGetCustomerMediaWithIdIraqService
{
    ResultDto<ResultCustomerMediaWithIdIraqDto> GetCustomerMediaWithIdIraq(RequestCustomerMediaWithIdIraqDto Request);
}