using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomer;

public interface IInsertCustomerIraqService
{
    Task<ResultWithValidationDto<ResultInsertCustomerIraqDto>> InsertCustomerIraq(CustomerInsertIraqFrm customerInsert);
}