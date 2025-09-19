using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerGuilds;

public interface IGetCustomerGuildsService
{
    ResultDto<List<ResultCustomerGuildsDto>> GetCustomerGuilds(RequestCustomerGuildsDto Request);
}