using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;



public interface IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppService
{
    ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppDto>
        InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp(
            InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppFrm request);
}