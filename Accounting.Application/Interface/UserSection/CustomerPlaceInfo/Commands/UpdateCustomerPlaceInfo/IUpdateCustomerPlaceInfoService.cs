using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.UpdateCustomerPlaceInfo;

public interface IUpdateCustomerPlaceInfoService
{
    public ResultDto UpdateCustomerPlaceInfo(UpdateCustomerPlaceInfoFrm Request);
}