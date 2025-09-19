using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.Users.Queries.GetUserDebtSmsLog;

/// <summary>
/// خروجی صفحه ارسال پیامک بدهی به مشتریان
/// </summary>
public class ResultGetUserDebtSmsLogDto
{
    public List<UserDataInGetUserDebSmsLogDto> Users { get; set; } = null!;
}