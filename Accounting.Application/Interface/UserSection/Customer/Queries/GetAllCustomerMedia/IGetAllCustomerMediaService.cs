using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomerMedia;

public interface IGetAllCustomerMediaService
{
    ResultDto<List<ResultGetAllCustomerMediaDto>> GetAllCustomerMedia(RequestGetAllCustomerMediaDto request);
}