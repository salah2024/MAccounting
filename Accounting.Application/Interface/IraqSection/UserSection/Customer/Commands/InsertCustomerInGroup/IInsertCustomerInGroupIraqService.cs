using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerInGroup;

public interface IInsertCustomerInGroupIraqService
{
    ResultDto InsertCustomerInGroupIraq(RequestInsertCustomerInGroupIraqDto Request);
}