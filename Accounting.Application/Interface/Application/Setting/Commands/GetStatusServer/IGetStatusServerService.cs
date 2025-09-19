using Accounting.Application.Services.Application.Setting.Commands.GetStatusServer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Setting.Commands.GetStatusServer;

public interface IGetStatusServerService
{
    ResultDto<ResultGetStatusServerDto> GetStatusServer();
}