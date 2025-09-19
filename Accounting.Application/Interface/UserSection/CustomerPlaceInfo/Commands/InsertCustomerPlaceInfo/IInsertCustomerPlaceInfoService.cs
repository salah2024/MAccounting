using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.InsertCustomerPlaceInfo;

public interface IInsertCustomerPlaceInfoService
{
    public ResultDto<ResultInsertCustomerPlaceInfoDto> InsertCustomerPlaceInfo(NewCustomerPlaceInfoFrm Request);
}