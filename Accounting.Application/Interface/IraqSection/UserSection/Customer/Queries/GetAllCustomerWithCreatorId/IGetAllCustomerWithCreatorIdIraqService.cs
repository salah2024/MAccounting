using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;

public interface IGetAllCustomerWithCreatorIdIraqService
{
    ResultDto<List<ResultGetAllCustomerWithCreatorIdIraqDto>> GetAllCustomerWithCreatorIdIraq(RequestGetAllCustomerWithCreatorIdIraqDto request);
}