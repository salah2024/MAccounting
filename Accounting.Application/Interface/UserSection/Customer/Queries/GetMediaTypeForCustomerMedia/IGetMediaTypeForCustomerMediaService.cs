using Accounting.Application.Services.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;

public interface IGetMediaTypeForCustomerMediaService
{
    ResultDto<List<ResultMediaTypeForCustomerMediaDto>> GetMediaTypeForCustomerMedia();
}