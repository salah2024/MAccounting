using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerTempWithId;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithId;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerTempWithId;

public interface IGetCustomerTempWithIdIraqService
{
    ResultDto<ResultGetCustomerTempWithIdIraqDto> GetCustomerTempWithIdIraq(RequestGetCustomerTempWithIdIraqDto Request);
}