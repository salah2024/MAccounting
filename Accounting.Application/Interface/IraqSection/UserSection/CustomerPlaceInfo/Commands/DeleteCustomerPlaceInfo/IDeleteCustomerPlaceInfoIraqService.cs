using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerPlaceInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;

public interface IDeleteCustomerPlaceInfoIraqService
{
    ResultDto DeleteCustomerPlaceInfoIraq(RequestDeleteCustomerPlaceInfoIraqDto Request);

}