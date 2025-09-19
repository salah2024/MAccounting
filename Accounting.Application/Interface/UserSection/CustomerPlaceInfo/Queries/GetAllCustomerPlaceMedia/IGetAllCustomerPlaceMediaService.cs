using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;

public interface IGetAllCustomerPlaceMediaService
{
    ResultDto<List<ResultGetAllCustomerPlaceMediaDto>> GetAllCustomerPlaceMedia(RequestGetAllCustomerPlaceMediaDto request);
}