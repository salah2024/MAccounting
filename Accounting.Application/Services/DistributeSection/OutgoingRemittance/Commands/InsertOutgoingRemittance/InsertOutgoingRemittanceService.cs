using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Forms;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;

public class InsertOutgoingRemittanceService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService) : IInsertOutgoingRemittanceService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    public async Task<ResultInsertOutgoingRemittanceDto> ExecuteAsync(InsertOutgoingRemittanceFrm request)
    {
        // کاربر جاری سیستم
        var creatorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        // تاریخ الان
        var now = _dateTimeService.GetDateTimeNow();
        // آخرین شماره حواله خروج
        var lastOutgoingRemittanceNumber = await _context.OutgoingRemittances
            .OrderByDescending(x => x.Number)
            .Select(x => x.Number)
            .FirstOrDefaultAsync();

        // اگر حواله خروجی وجود نداشته باشد یعنی اولین حواله خروج است
        if (lastOutgoingRemittanceNumber is default(int))
        {
            // گرفتن شماره شروع حواله خروج از جدول تنظیمات
            lastOutgoingRemittanceNumber = (int)(await _context.QuestionSettings.Where(x => x.Abbreviation == "ORSN")
                .Select(x => x.Settings.First().AnswerValue).SingleAsync())!;
        }
        else lastOutgoingRemittanceNumber++;
        // موجودیت حواله خروج برای ایجاد
        var outgoingRemittanceToCreate = new clsOutgoingRemittance()
        {
            CreatorId = creatorId,
            InsertDateTime = now,
            DistributorId = request.DistributorId,
            DriverId = request.DriverId,
            Number = lastOutgoingRemittanceNumber
        };

        // افزودن فاکتور ها
        foreach (var factorId in request.FactorIds)
        {
            outgoingRemittanceToCreate.Factors.Add(new clsOutgoingRemittanceFactor()
            {
                CreatorId = creatorId,
                InsertDateTime = now,
                SellFactorId = factorId
            });
        }

        _context.OutgoingRemittances.Add(outgoingRemittanceToCreate);
        await _context.SaveChangesAsync();
        return new ResultInsertOutgoingRemittanceDto
        {
            OutgoingRemittanceId = outgoingRemittanceToCreate.ID,
            OutgoingRemittanceNumber = outgoingRemittanceToCreate.Number
        };
    }
}