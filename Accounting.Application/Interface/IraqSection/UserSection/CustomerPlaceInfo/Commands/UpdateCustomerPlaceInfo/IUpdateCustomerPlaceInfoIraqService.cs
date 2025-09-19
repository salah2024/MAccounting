using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;

public interface IUpdateCustomerPlaceInfoIraqService
{
    public ResultDto UpdateCustomerPlaceInfoIraq(UpdateCustomerPlaceInfoIraqFrm Request);
}