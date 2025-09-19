using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerWithFullNameOrMobileForSiteApp;

public interface IGetCustomerWithFullNameOrMobileForSiteAppService
{
    ResultDto<List<ResultGetCustomerWithFullNameOrMobileForSiteAppDto>> GetCustomerWithFullNameOrMobileForSiteApp(
        RequestGetCustomerWithFullNameOrMobileForSiteAppDto request);
}