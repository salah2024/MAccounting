using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.SendDebtSmsLog.Queries;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Accounting.Common.Pagination;
using DbLogger.Core.Migrations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Application.Services.UserSection.SendDebtSmsLog.Queries.GetSendDebtSmsLog;

public class GetSendDebtSmsLogService(
    IDataBaseContext context,
    IDateTimeService dateTimeService) : IGetSendDebtSmsLogService
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    public async Task<ResultDto<ResultGetSendDebtSmsLogDto>> ExecuteAsync(RequestGetSendDebtSmsLogDto request)
    {
        var now = _dateTimeService.GetDateTimeNow();
        var startDateOfToday = now.Date;
        var endDateOfToday = now.Date.AddDays(1).AddTicks(-1);

        var result = new ResultDto<ResultGetSendDebtSmsLogDto> { IsSuccess = true, Data = new() };

        // تعداد پیامک های ارسالی امروز
        var smsStatus = await _context.SendDebtSmsLogs
            .Where(x => x.InsertDateTime >= startDateOfToday)
            .Where(x => x.InsertDateTime <= endDateOfToday)
            .Select(x => new
            {
                x.DebtSmsStatus,
                x.AccountNumberSmsStatus
            })
            .ToListAsync();

        result.Data.SentDebtSmsCountOfToday = smsStatus.Count;
        result.Data.SentDebtSmsCountOfTodayWithOkStatus = smsStatus.Count(x => x.DebtSmsStatus == KaveNegarSmsStatus.Delivered);
        result.Data.SentDebtSmsCountOfTodayWithInQueueStatus = smsStatus
            .Count(x => x.DebtSmsStatus == KaveNegarSmsStatus.InQueue ||
                        x.DebtSmsStatus == KaveNegarSmsStatus.Scheduled ||
                        x.DebtSmsStatus == KaveNegarSmsStatus.SentToOperator ||
                        x.DebtSmsStatus == KaveNegarSmsStatus.SentToOperatorAlt);

        result.Data.SentAccountNumberSmsCountOfTodayWithOkStatus = smsStatus
            .Count(x =>
                x.DebtSmsStatus == KaveNegarSmsStatus.Failed ||
                x.DebtSmsStatus == KaveNegarSmsStatus.Undelivered ||
                x.DebtSmsStatus == KaveNegarSmsStatus.Cancelled ||
                x.DebtSmsStatus == KaveNegarSmsStatus.InvalidId);

        result.Data.SentAccountNumberSmsCountOfTodayWithInQueueStatus = smsStatus.Count(x => x.AccountNumberSmsStatus == KaveNegarSmsStatus.Delivered);
        result.Data.SentDebtSmsCountOfTodayWithInQueueStatus = smsStatus
            .Count(x => x.AccountNumberSmsStatus == KaveNegarSmsStatus.InQueue ||
                        x.AccountNumberSmsStatus == KaveNegarSmsStatus.Scheduled ||
                        x.AccountNumberSmsStatus == KaveNegarSmsStatus.SentToOperator ||
                        x.AccountNumberSmsStatus == KaveNegarSmsStatus.SentToOperatorAlt);
        result.Data.SentAccountNumberSmsCountOfTodayWithNOkStatus = smsStatus
            .Count(x =>
                x.AccountNumberSmsStatus == KaveNegarSmsStatus.Failed ||
                x.AccountNumberSmsStatus == KaveNegarSmsStatus.Undelivered ||
                x.AccountNumberSmsStatus == KaveNegarSmsStatus.Cancelled ||
                x.AccountNumberSmsStatus == KaveNegarSmsStatus.InvalidId);

        var query = _context.Users
            .Where(user => user.SendDebtSmsLogs.Any())
            .OrderByDescending(user => user.SendDebtSmsLogs.Max(log => log.InsertDateTime))
            .AsQueryable();
        var searchTerm = request.SearchTerm?.Trim();
        if (searchTerm is { Length: >= 3 })
        {
            query = query.Where(x =>
                x.PhoneNumber!.Contains(searchTerm) || (x.FirstName + " " + x.LastName).Contains(searchTerm));
        }

        var paginationResult = await query.Select(u => new ResultUserInfoForGetSendDebtSmsLogDto()
        {
            FullName = u.FirstName + " " + u.LastName,
            PhoneNumber = u.PhoneNumber!,
            SentDebtSmsCount = u.SendDebtSmsLogs.Count(),
            LastSentSmsDateTime = FunctionPublic.ConvertToPersianDate(u.SendDebtSmsLogs.Max(log => log.InsertDateTime))
        }).GenericPaginationAsync(new RequestPagination(request.Page, PageItemsCount.Ten));
        result.Data.Users = await paginationResult.Query.AsNoTracking().ToListAsync();
        result.ListCount = paginationResult.ItemsCount;
        return result;
    }
}