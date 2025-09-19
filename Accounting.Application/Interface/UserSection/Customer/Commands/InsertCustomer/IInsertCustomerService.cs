using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomer;

public interface IInsertCustomerService
{
    ResultWithValidationDto<ResultInsertCustomerDto> InsertCustomer(CustomerInsertFrm customerInsert);
}