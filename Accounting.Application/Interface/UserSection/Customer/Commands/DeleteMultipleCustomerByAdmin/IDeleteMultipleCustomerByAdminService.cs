using Accounting.Application.Services.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.DeleteMultipleCustomerByAdmin;

public interface IDeleteMultipleCustomerByAdminService
{
    Task<ResultDto> DeleteMultipleCustomerByAdmin(List<RequestDeleteMultipleCustomerByAdminDto> reqFrm);
}