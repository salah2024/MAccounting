using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomerWithCreatorId;

public interface IGetAllCustomerWithCreatorIdService
{
    ResultDto<List<ResultGetAllCustomerWithCreatorIdDto>> GetAllCustomerWithCreatorId(RequestGetAllCustomerWithCreatorIdDto request);
}