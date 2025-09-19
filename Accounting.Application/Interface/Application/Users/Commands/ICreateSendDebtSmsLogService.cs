using Accounting.Application.Services.Application.Users.Commands.CreateSendDebtSmsLog;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Commands;

public interface ICreateSendDebtSmsLogService
{
    /// <summary>
    /// ایجاد لاگ ارسال پیامک بدهی به مشتری
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultCreateSendDebtSmsLogDto>> ExecuteAsync(RequestCreateSendDebtSmsLogDto request);
}