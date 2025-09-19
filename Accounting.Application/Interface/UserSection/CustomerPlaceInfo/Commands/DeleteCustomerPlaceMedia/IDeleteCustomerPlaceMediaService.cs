using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceMedia;

public interface IDeleteCustomerPlaceMediaService
{
    ResultDto DeleteCustomerPlaceMedia(RequestDeleteCustomerPlaceMediaDto request);
}