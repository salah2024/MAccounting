using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.Users.Queries.GetUserDebtSmsLog;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Queries;

public interface IGetUserDebtSmsLogService
{
    /// <summary>
    /// سرویس برای گرفتن دیتای صفحه ارسال پیامک بدهی به مشتریان
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultGetUserDebtSmsLogDto>> ExecuteAsync(RequestGetUserDebtSmsLogDto request);
}
