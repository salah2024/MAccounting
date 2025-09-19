using Accounting.Application.Dtos;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Common.SendEMail;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.User.Commands.InsertUser;
using Accounting.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Helpers;
using Accounting.Common.Mvc;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomer;

public class InsertCustomerIraqService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService,
    IApplicationUserManager userManager,
    IViewRendererService viewRendererService)
    : IInsertCustomerIraqService
{

    #region DP

    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    #endregion
    #region GenerateUserNameForUserForeign

    public string GenerateUserNameForUserForeign()
    {
        bool blnCheckExistUserName = true; // بررسی موجود بودن نام کاربری
        long randomNumberForUseUserName = 0; // ایجاد نام کاربری برای کاربر جدید
        while (blnCheckExistUserName)
        {
            randomNumberForUseUserName = NumberHelpers.GenerateRandomNumberSafely(112131, 969798);
            blnCheckExistUserName = _context.UserIdentities.Any(x => x.UserName == randomNumberForUseUserName.ToString());
        }
        return randomNumberForUseUserName.ToString();
    }

    #endregion

    public async Task<ResultWithValidationDto<ResultInsertCustomerIraqDto>> InsertCustomerIraq(CustomerInsertIraqFrm customerInsert)
    {
        var result = new ResultWithValidationDto<ResultInsertCustomerIraqDto>();

        var language = await _context.BaseInfos.FirstOrDefaultAsync(x =>
            x.ID == customerInsert.LanguageId && x.BaseInfoType.Name == "Language");

        // آیا زبان کاربر در پایگاه داده وجود دارد
        if (language is null)
        {
            result.Message = "User language id is not found!";
            return result;
        }

        var iraq = await _context.ProvinceCities.FirstAsync(x => x.Name.ToLower() == "Iraq");
        var user = new clsUserInfo
        {
            FirstName = customerInsert.FirstName,
            LastName = customerInsert.LastName,
            PhoneNumber = "964" + customerInsert.Mobile,
            NationalityId = iraq.ID,
            LanguageId = customerInsert.LanguageId,
            EmailCheckCode = Guid.NewGuid(),
            InsertDateTime = _now,
            Email = customerInsert.Email,
            HasEmail = true,
            UserName = customerInsert.Email
        };

        var createUserResult = await userManager.CreateAsync(user, customerInsert.Mobile);
        if (createUserResult.Succeeded)
        {
            _context.UserInRoles.Add(new clsUserInRole()
            {
                UserId = user.Id,
                RoleId = ConstantKeys.CustomerRoleId,
                InsertDateTime = _now,
            });
            await _context.SaveChangesAsync();

            var emailBody = await viewRendererService.RenderViewToStringAsync($"~/EmailTemplates/RegisterUserEmail-{language.Name}.cshtml",
                new RegisterUserEmailDto()
                {
                    FullName = user.FirstName + " " + user.LastName,
                    Password = customerInsert.Mobile,
                    ActivationLink = $"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}/api/CustomerIraq/ConfirmEmailIraq?email={user.Email}&activationToken={user.EmailCheckCode}"
                });
            await SendEmailService.SendEmailAsync(customerInsert.Email, "Confirm your email", emailBody);

            return new ResultWithValidationDto<ResultInsertCustomerIraqDto>
            {
                IsSuccess = true,
                Data = new ResultInsertCustomerIraqDto
                {
                    CustomerId = user.Id
                }
            };
        }

        return result;
    }
}