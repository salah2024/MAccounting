using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetVisitorRegistrationStatisticsByPreviousDays;
using Accounting.Common.Constants;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Application.Services.UserSection.User.Queries.GetVisitorRegistrationStatisticsByPreviousDays;

public class GetVisitorRegistrationStatisticsByPreviousDaysService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService)
    : IGetVisitorRegistrationStatisticsByPreviousDaysService
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<List<int>> ExecuteAsync(byte previousDaysCount)
    {
        if (previousDaysCount > 20)
        {
            previousDaysCount = 20;
        }
        var visitorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var customerRoleId = ConstantKeys.CustomerRoleId;
        var now = _dateTimeService.GetDateTimeNow();

        var startTime = DateTime.Now.AddDays(-previousDaysCount).Date;
        // دریافت تعداد ثبت‌نام‌ها که بر اساس تاریخ گروه‌بندی شده‌اند
        var registrationCounts = await _context.Users
            .Where(x => x.CreatorId == visitorId)
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == customerRoleId))
            .Where(x => x.InsertDateTime >= startTime)
            .GroupBy(x => x.InsertDateTime.Date)
            .Select(g => new
            {
                Date = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        // ایجاد یک لیست برای نگهداری تعداد ثبت‌نام‌ها برای `مقدار مشخص` روز گذشته، که به‌طور پیش‌فرض با صفر پر شده است
        var previousDaysCounts = new List<int>(new int[previousDaysCount]);

        // پر کردن تعداد ثبت‌نام‌ها برای روزهایی که ثبت‌نام وجود داشته
        foreach (var registration in registrationCounts)
        {
            var dayIndex = (now - registration.Date).Days;
            if (dayIndex >= 0 && dayIndex < previousDaysCount)
            {
                previousDaysCounts[dayIndex] = registration.Count;
            }
        }

        previousDaysCounts.Reverse();
        // برگرداندن تعداد ثبت‌نام‌ها
        return previousDaysCounts;
    }
}
