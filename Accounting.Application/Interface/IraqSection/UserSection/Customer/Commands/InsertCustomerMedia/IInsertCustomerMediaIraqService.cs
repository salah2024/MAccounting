using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerMedia;

public interface IInsertCustomerMediaIraqService
{
    ResultDto InsertCustomerMediaIraq(NewCustomerMediaIraqFrm request);
}