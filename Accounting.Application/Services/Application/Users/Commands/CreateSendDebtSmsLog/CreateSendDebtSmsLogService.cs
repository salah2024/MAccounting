using Accounting.Application.Interface.Application.Users.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.UserManager;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Accounting.Common.Senders.Sms;
using Kavenegar;

namespace Accounting.Application.Services.Application.Users.Commands.CreateSendDebtSmsLog;

public class CreateSendDebtSmsLogService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService) : ICreateSendDebtSmsLogService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    public async Task<ResultDto<ResultCreateSendDebtSmsLogDto>> ExecuteAsync(RequestCreateSendDebtSmsLogDto request)
    {
        var result = new ResultDto<ResultCreateSendDebtSmsLogDto>();

        if (!IsValidPersianDate(request.DebtDueDate))
        {
            return result;
        }

        var user = await _context.Users
            .Where(x => x.Id == request.UserId)
            .Select(x => new
            {
                FullName = x.FirstName + " " + x.LastName,
                PhoneNumber = x.PhoneNumber
            })
            .FirstOrDefaultAsync();
        if (user?.PhoneNumber is null)
        {
            result.Message = "User not found!";
            return result;
        }

        var creatorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var priceTpe = request.IsRial ? "ریال" : "تومان";
        var sendDebtSmsLogToCreate = new clsSendDebtSmsLog()
        {
            InsertDateTime = _dateTimeService.GetDateTimeNow(),
            CreatorId = creatorId,
            UserId = request.UserId,
            SmsBody =
                $"مشتری: {user.FullName}, بدهی: {request.Price:N0} {priceTpe}, سر رسید بدهی: {request.DebtDueDate}"
        };
        _context.SendDebtSmsLogs.Add(sendDebtSmsLogToCreate);
        await _context.SaveChangesAsync();

        // پیامک بدهی
        var smsResult1 = await KaveNegar.SendUserDebtSms(user.PhoneNumber, "SendDebtorAmount", user.FullName, request.Price.ToString("N0") + " " + priceTpe, request.DebtDueDate);
        sendDebtSmsLogToCreate.MessageIdFromKaveNegar = smsResult1.Messageid;
        sendDebtSmsLogToCreate.AccountNumberSmsStatus = (KaveNegarSmsStatus)smsResult1.Status;

        // پیامک شماره حساب
        var smsResult2 = await KaveNegar.SendKardaniAccountInfo(user.PhoneNumber);
        sendDebtSmsLogToCreate.MessageIdFromKaveNegar = smsResult2.First().Messageid;
        sendDebtSmsLogToCreate.AccountNumberSmsStatus = (KaveNegarSmsStatus)smsResult2.First().Status;

        await _context.SaveChangesAsync();
        result.Message = "پیامک با موفقیت ارسال شد";
        result.IsSuccess = true;
        return result;
    }

    bool IsValidPersianDate(string date)
    {
        try
        {
            // جدا کردن بخش‌های سال، ماه و روز
            var parts = date.Split('/');
            if (parts.Length != 3)
                return false;

            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);
            int day = int.Parse(parts[2]);

            // بررسی اعتبار تاریخ با PersianCalendar
            PersianCalendar persianCalendar = new PersianCalendar();
            DateTime validDate = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);

            // اگر تاریخ معتبر باشد، خطا نمی‌دهد
            return true;
        }
        catch
        {
            // هر خطایی نشان‌دهنده نامعتبر بودن تاریخ است
            return false;
        }
    }
}