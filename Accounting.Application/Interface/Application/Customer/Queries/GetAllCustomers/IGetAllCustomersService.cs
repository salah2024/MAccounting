using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomers;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomers;

public interface IGetAllCustomersForAppService
{
    /// <summary>
    /// گرفتن تمامی مشتریان برای اپلیکیشن
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<List<ResultGetAllCustomersForAppDto>>> ExecuteAsync(RequestGetAllCustomersForApplicationDto request);
}