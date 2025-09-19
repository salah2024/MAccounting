using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;

public interface IDeleteMultipleCustomerByAdminIraqService
{
    Task<ResultDto> DeleteMultipleCustomerByAdminIraq(List<RequestDeleteMultipleCustomerByAdminIraqDto> reqFrm);
}