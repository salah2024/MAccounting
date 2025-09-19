using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.UpdateBaseInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.UpdateBaseInfo;

public interface IUpdateBaseInfoService
{
    ResultDto UpdateBaseInfo(UpdateBaseInfoFrm reqFrm);
}