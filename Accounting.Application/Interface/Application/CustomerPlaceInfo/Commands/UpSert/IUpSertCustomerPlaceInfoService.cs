using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSert;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSert;

public interface IUpSertCustomerPlaceInfoService
{
    Task<ResultDto<ResultUpsertCustomerPlaceInfoDto>> UpSertCustomerPlaceInfoAsync(InsertNewCustomerPlaceInfoFrm request);
}