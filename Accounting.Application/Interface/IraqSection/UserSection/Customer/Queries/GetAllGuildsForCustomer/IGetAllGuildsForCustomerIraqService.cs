using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllGuildsForCustomer;

public interface IGetAllGuildsForCustomerIraqService
{
    ResultDto<List<ResultAllGuildsForCustomerIraqDto>> GetAllGuildsForCustomerIraq(ResultGetTokenDto reqFrm);
}