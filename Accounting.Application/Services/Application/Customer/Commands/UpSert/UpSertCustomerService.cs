using System.Globalization;
using Accounting.Application.Interface.Application.Customer.Commands.UpSert;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.Customer.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Customer.Commands.UpSert;

public class UpsertCustomerService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService,
    IApplicationUserManager userManager) : IUpsertCustomerService
{
    public async Task<ResultDto<ResultUpsertCustomerDto>> ExecuteAsync(UpsertCustomerFrm request)
    {
        var result = new ResultDto<ResultUpsertCustomerDto>();
        // بررسی ملیت
        if (!await context.ProvinceCities.Where(x => x.ParentId == null)
                .AnyAsync(x => x.ID == request.NationalityId))
        {
            return result;
        }

        var creatorId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        // زبان ویزیتور را برای مشتری ثبت میکنیم
        var visitorLanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var now = dateTimeService.GetDateTimeNow();

        clsUserInfo customer = null;

        if (request.Id != null)
        {
            customer = await context.Users.FirstOrDefaultAsync(u => u.Id == request.Id);
            if (customer == null)
            {
                result.Message = "مشتی یافت نشد";
                return result;
            }
        }

        // آیدی مشتری که ایجاد میشود
        Guid customerId = default;
        // ایجاد مشتری
        if (customer == null)
        {
            // نحوه تولید رمز عبور
            //var generatePasswordType = await _context.QuestionSettings
            //    .Where(x => x.Abbreviation == "GPFNUT")
            //    .Select(x => x.Settings.FirstOrDefault().Answer.Name)
            //    .FirstOrDefaultAsync();

            string? generatePasswordType = null;

            // رمز عبور مشتری
            var customerPassword = "12345678aA@";
            // رمز عبور از پیش تغیین شده
            if (generatePasswordType == "definition")
            {
                var defaultPassword = await context.QuestionSettings
                    .Where(x => x.Abbreviation == "DPFNU")
                    .Select(x => x.Settings.FirstOrDefault().AnswerValueText)
                    .FirstOrDefaultAsync();
                if (defaultPassword != null)
                {
                    customerPassword = defaultPassword;
                }
            }
            // رمز عبور، همان شماره موبایل باشد
            else if (generatePasswordType == "mobilenum")
            {
                customerPassword = request.PhoneNumber;
            }

            // مشتری که قرار است ایجاد شود
            var customerToAdd = new clsUserInfo
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                NationalCode = request.NationalCode,
                InsertDateTime = now,
                NationalityId = request.NationalityId,
                Gender = request.Gender,
                BirthDate = ConvertPersianToGregorian(request.BirthDate),
                LanguageId = visitorLanguageId,
                CreatorId = creatorId,
                Email = $"{Guid.NewGuid()}@kardanico.ir",
                UserName = request.PhoneNumber,
                Status = BalanceStatus.Balanced
            };
            var createCustomerResult = await userManager.CreateAsync(customerToAdd, customerPassword);
            if (!createCustomerResult.Succeeded)
            {
                return result;
            }
            customerToAdd.UserInRoles.Add(new clsUserInRole()
            {
                CreatorId = creatorId,
                InsertDateTime = now,
                RoleId = ConstantKeys.CustomerRoleId
            });
            customerId = customerToAdd.Id;
            await context.SaveChangesAsync();
            result.Message = ConstantKeys.InsertDoneSuccessfully;
        }
        // ویرایش مشتری
        else
        {
            // آیا این مشتری سازنده دارد ؟
            if (customer.CreatorId != null)
            {
                // آیا ویزیتور داخل سیستم قصد دارد مشتری یک ویزیتور دیگر را ویرایش کند ؟
                if (customer.CreatorId != creatorId)
                {
                    result.Message = "این مشتری توسط ویزیتور دیگری ثبت شده است و توسط شما قابل ویرایش نیست";
                    return result;
                }
            }

            // مشتری که تایید شده است قابلیت ویرایش ندارد
            if (customer.IsConfirm)
            {
                result.Message = "این کاربر قبلا تایید شده است و قابل ویرایش نیست";
                return result;
            }

            // آیا شماره تلفن را تغییر داده است
            if (customer.PhoneNumber != request.PhoneNumber)
            {
                // آیا شماره تلفن جدید یونیک است
                if (await context.Users.AnyAsync(x => x.PhoneNumber == request.PhoneNumber))
                {
                    result.Message = "این شماره تلفن برای فرد دیگری ثبت شده است";
                    return result;
                }
            }

            customer.PhoneNumber = request.PhoneNumber;
            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.NationalCode = request.NationalCode;
            customer.BirthDate = ConvertPersianToGregorian(request.BirthDate);
            customer.NationalityId = request.NationalityId;
            customer.Gender = request.Gender;
            customer.CreatorId = creatorId;
            customer.UpdaterId = creatorId;
            customer.InsertDateTime = now;
            customer.UpdateDateTime = now;
            customerId = customer.Id;
            await context.SaveChangesAsync();
            result.Message = ConstantKeys.UpdateDoneSuccessfully;
        }

        result.IsSuccess = true;
        result.Data = new()
        {
            CustomerId = customerId
        };
        return result;
    }

    private static DateTime? ConvertPersianToGregorian(string? persianDate)
    {
        if (persianDate is null)
            return null;
        var persianCalendar = new PersianCalendar();
        var splitPersianDate = persianDate.Split('/');
        var year = int.Parse(splitPersianDate[0]);
        var month = int.Parse(splitPersianDate[1]);
        var day = int.Parse(splitPersianDate[2]);
        return persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
    }
}