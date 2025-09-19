using Accounting.Application.Interface.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;

public class GetVisitorRegistrationStatisticsByVisitorId(IDataBaseContext context, IDateTimeService dateTimeService)
    : IGetVisitorRegistrationStatisticsByVisitorId
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    public async Task<List<int>> ExecuteAsync(byte previousDaysCount, Guid visitorId)
    {
        var customerRoleId = ConstantKeys.CustomerRoleId;
        var now = _dateTimeService.GetDateTimeNow();

        // دریافت تعداد ثبت‌نام‌ها که بر اساس تاریخ گروه‌بندی شده‌اند
        var registrationCounts = await _context.Users
            .Where(x => x.CreatorId == visitorId)
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == customerRoleId))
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