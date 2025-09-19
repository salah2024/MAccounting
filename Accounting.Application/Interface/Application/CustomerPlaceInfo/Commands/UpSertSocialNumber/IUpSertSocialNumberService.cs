using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;
using Accounting.Common.Dto;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Forms;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;

public interface IUpSertSocialNumberService
{
    Task<ResultDto<ResultUpSertSocialNumberDto>> UpSertSocialNumberAsync(InsertNewSocialNumberFrm request);
}