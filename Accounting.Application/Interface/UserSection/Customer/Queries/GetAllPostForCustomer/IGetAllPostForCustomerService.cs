using Accounting.Application.Services.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllPostForCustomer;

public interface IGetAllPostForCustomerService
{
    Task<ResultDto<List<ResultGetAllPostForCustomerDto>>> GetAllPostForCustomer(ResultGetTokenDto reqFrm);
}