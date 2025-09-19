using Accounting.Application.Services.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetSocialNumberTypeForUpdateCustomer;

public interface IGetSocialNumberTypeForUpdateCustomerService
{
    ResultDto<List<ResultGetSocialNumberTypeForUpdateCustomerDto>> GetSocialNumberTypeForUpdateCustomer();
}