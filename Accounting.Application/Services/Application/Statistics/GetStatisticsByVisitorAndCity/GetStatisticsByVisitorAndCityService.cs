using Accounting.Application.Interface.Application.Statistics.GetStatisticsByVisitorAndCity;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Data.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.Statistics.GetStatisticsByVisitorAndCity;

public class GetStatisticsByVisitorAndCityService(IDataBaseContext context, IDateTimeService dateTimeService): IGetStatisticsByVisitorAndCityService
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    public async Task<ResultDto<ResultGetStatisticsByVisitorAndCityDto>> GetStatisticsByVisitorAndCityAsync(RequestGetStatisticsByVisitorAndCityDto request)
    {
        DateTime _now = _dateTimeService.GetDateTimeNow();
        var lstUsers = _context.Users.Where(x => x.CreatorId == request.visitorId);
        var lstCustomerPlaceInfo = _context.CustomerPlaceInfo.Where(x => x.CreatorId == request.visitorId);

        DateTime TodayLastTime = _now.Date.AddDays(1).AddTicks(-1);
        DateTime startDayOfCurrentWeek = _dateTimeService.GetStartOfCurrentWeek();
        DateTime StartOfCurrentMonthDateTime = _dateTimeService.GetStartOfCurrentMonthDateTime();

        long AllCustomerCount = await lstUsers.LongCountAsync();
        long TodayCustomerCount = await lstUsers.LongCountAsync(x => x.InsertDateTime >= _now.Date && x.InsertDateTime <= TodayLastTime);
        long CurrentWeekCustomerCount = await lstUsers.LongCountAsync(x => x.InsertDateTime >= startDayOfCurrentWeek && x.InsertDateTime <= TodayLastTime);
        long CurrentMonthCustomerCount = await lstUsers.LongCountAsync(x => x.InsertDateTime >= StartOfCurrentMonthDateTime && x.InsertDateTime <= TodayLastTime);

        long AllCustomerPlaceCount = await lstCustomerPlaceInfo.LongCountAsync();
        long TodayCustomerPlaceCount = await lstCustomerPlaceInfo.LongCountAsync(x => x.InsertDateTime >= _now.Date && x.InsertDateTime <= TodayLastTime);
        long CurrentWeekCustomerPlaceCount = await lstCustomerPlaceInfo.LongCountAsync(x => x.InsertDateTime >= startDayOfCurrentWeek && x.InsertDateTime <= TodayLastTime);
        long CurrentMonthCustomerPlaceCount = await lstCustomerPlaceInfo.LongCountAsync(x => x.InsertDateTime >= StartOfCurrentMonthDateTime && x.InsertDateTime <= TodayLastTime);


        ResultGetStatisticsByVisitorAndCityDto lstResult = new ResultGetStatisticsByVisitorAndCityDto
        {
            AllCustomerCount = AllCustomerCount,
            TodayCustomerCount = TodayCustomerCount,
            CurrentWeekCustomerCount = CurrentWeekCustomerCount,
            CurrentMonthCustomerCount = CurrentMonthCustomerCount,

            AllCustomerPlaceCount= AllCustomerPlaceCount,
            TodayCustomerPlaceCount= TodayCustomerPlaceCount,
            CurrentWeekCustomerPlaceCount= CurrentWeekCustomerPlaceCount,
            CurrentMonthCustomerPlaceCount= CurrentMonthCustomerPlaceCount,
        };

        return new ResultDto<ResultGetStatisticsByVisitorAndCityDto>
        {
            Data = lstResult,
            IsSuccess = true,
            ListCount = 0,
            Message = ConstantKeys.RecordFound,
        };
    }
}

public class ResultGetStatisticsByVisitorAndCityDto
{
    public long AllCustomerCount { get; set; }
    public long TodayCustomerCount { get; set; }
    public long CurrentWeekCustomerCount { get; set; }
    public long CurrentMonthCustomerCount { get; set; }
    public long AllCustomerPlaceCount { get; set; }
    public long TodayCustomerPlaceCount { get; set; }
    public long CurrentWeekCustomerPlaceCount { get; set; }
    public long CurrentMonthCustomerPlaceCount { get; set; }

}

public class RequestGetStatisticsByVisitorAndCityDto
{
    public Guid visitorId { get; set; }
    public Guid? cityId { get; set; }
}
