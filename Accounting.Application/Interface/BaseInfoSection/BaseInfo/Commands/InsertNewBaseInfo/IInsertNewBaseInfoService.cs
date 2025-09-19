using Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.InsertNewBaseInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;

public interface IInsertNewBaseInfoService
{
    ResultDto<ResultInsertNewBaseInfoDto> InsertNewBaseInfo(NewBaseInfoFrm reqFrm);
}