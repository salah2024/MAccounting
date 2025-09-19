using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetMediaTypeForCustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetMediaTypeForCustomerPlaceMedia;

public interface IGetMediaTypeForCustomerPlaceMediaService
{
    ResultDto<List<ResultMediaTypeForCustomerPlaceMediaDto>> GetMediaTypeForCustomerPlaceMedia();
}