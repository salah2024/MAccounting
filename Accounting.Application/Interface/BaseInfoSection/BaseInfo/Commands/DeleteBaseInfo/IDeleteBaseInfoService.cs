using Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.DeleteBaseInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.DeleteBaseInfo;

public interface IDeleteBaseInfoService
{
    ResultDto DeleteBaseInfo(RequestDeleteBaseInfoDto request);
}