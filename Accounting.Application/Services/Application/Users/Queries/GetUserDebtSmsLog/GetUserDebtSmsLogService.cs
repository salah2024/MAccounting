using Accounting.Application.Interface.Application.Users.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Application.Users.Queries.GetUserDebtSmsLog;

public class GetUserDebtSmsLogService(IDataBaseContext context) : IGetUserDebtSmsLogService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<ResultGetUserDebtSmsLogDto>> ExecuteAsync(RequestGetUserDebtSmsLogDto request)
    {
        var result = new ResultDto<ResultGetUserDebtSmsLogDto>();

        _context.Users.Where(x => x.IsConfirm);

        await _context.SaveChangesAsync();
        return result;
    }
}
