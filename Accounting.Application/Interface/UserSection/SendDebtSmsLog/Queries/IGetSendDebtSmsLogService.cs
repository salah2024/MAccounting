using Accounting.Application.Services.UserSection.SendDebtSmsLog.Queries.GetSendDebtSmsLog;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.SendDebtSmsLog.Queries;

public interface IGetSendDebtSmsLogService
{
    /// <summary>
    /// گرفتن لیست پیامک های بدهی ارسال شده
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultGetSendDebtSmsLogDto>> ExecuteAsync(RequestGetSendDebtSmsLogDto request);
}