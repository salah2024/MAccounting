using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.DeleteCustomerPlaceInfo;

public interface IDeleteCustomerPlaceInfoService
{
    ResultDto DeleteCustomerPlaceInfo(RequestDeleteCustomerPlaceInfoDto Request);

}