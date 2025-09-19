using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.CustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;

public interface IInsertCustomerPlaceMediaIraqService
{
    ResultDto InsertCustomerPlaceMediaIraq(NewCustomerPlaceMediaIraqFrm request);
}