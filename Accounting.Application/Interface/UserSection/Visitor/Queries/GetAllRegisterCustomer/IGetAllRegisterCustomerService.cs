using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllRegisterCustomer;

public interface IGetAllRegisterCustomerService
{
    ResultDto<List<ResultGetAllRegisterCustomerDto>>
        GetAllRegisterCustomer(RequestGetAllRegisterCustomerDto reqFrm);
}