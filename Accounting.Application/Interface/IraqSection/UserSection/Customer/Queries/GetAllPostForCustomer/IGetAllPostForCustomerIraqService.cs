using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllPostForCustomer;

public interface IGetAllPostForCustomerIraqService
{
    Task<ResultDto<List<ResultGetAllPostForCustomerIraqDto>>> GetAllPostForCustomerIraq(ResultGetTokenDto reqFrm);
}