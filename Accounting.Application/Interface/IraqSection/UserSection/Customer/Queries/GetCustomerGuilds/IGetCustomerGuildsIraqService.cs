using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerGuilds;

public interface IGetCustomerGuildsIraqService
{
    ResultDto<List<ResultCustomerGuildsIraqDto>> GetCustomerGuildsIraq(RequestCustomerGuildsIraqDto Request);
}