using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;

public interface IDeleteCustomerPlaceMediaIraqService
{
    ResultDto DeleteCustomerPlaceMediaIraq(RequestDeleteCustomerPlaceMediaIraqDto request);
}