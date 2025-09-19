using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;

public interface IInsertCustomerPlaceInfoIraqService
{
    public ResultDto<ResultInsertCustomerPlaceInfoIraqDto> InsertCustomerPlaceInfoIraq(NewCustomerPlaceInfoIraqFrm Request);
}