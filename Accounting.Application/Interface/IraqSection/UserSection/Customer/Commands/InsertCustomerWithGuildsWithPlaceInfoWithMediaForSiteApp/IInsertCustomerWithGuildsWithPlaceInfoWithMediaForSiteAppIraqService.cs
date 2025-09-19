using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;



public interface IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService
{
    ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto>
        InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraq(
            InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqFrm request);
}