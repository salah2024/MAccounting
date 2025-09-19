using Accounting.Application.Interface.UserSection.User.Commands.VerifyCodeInRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Helpers;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Securities;

namespace Accounting.Application.Services.UserSection.User.Commands.VerifyCodeInRegistration;

public class VerifyCodeInRegistrationService(
    IDataBaseContext context,
    IDateTimeService dateTimeService,
    IApplicationUserManager userManager) : IVerifyCodeInRegistrationService
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IApplicationUserManager _userManager = userManager;

    public async Task<ResultDto<ResultVerifyCodeInRegistrationDto>> ExecuteAsync(RequestVerifyCodeInRegistrationDto request)
    {
        var result = new ResultDto<ResultVerifyCodeInRegistrationDto>();
        var splitToken = request.Token.DecryptString().Split("|");
        var mobileFromToken = splitToken.First();
        //var randomToken = Guid.Parse(splitToken.Last());
        if (mobileFromToken != request.Mobile)
        {
            return result;
        }

        var checkRegisterByMobile = await _context.RegistrationByMobile
            //.Where(x=>x.RandomToken == randomToken)
            .FirstOrDefaultAsync(x => x.Mobile == request.Mobile);
        if (checkRegisterByMobile is null)
        {
            return result;
        }

        if (checkRegisterByMobile.ActivationCode != request.ActivationCode)
        {
            result.Message = "Activation code is incorrect!";
            checkRegisterByMobile.FailedAttemptsCount++;
            await _context.SaveChangesAsync();
            return result;
        }

        var now = _dateTimeService.GetDateTimeNow();
        var nowUtc = now.ToUniversalTime();
        if (checkRegisterByMobile.CodeSendAtUtc.AddMinutes(2) - nowUtc < TimeSpan.Zero)
        {
            result.Message = "Activation code is expired!";
            return result;
        }

        if (await _context.Users.Where(x => x.PhoneNumber == request.Mobile)
            .Where(x => x.PhoneNumberConfirmed).AnyAsync())
        {
            result.Message = "This phone number is registered before!";
            return result;
        }

        var userPassword = Random.Shared.Next(1, 999_999).ToString().PadLeft(6, '0');
        var hashedUserPassword = HashEncode.HashPassword(userPassword);
        var userToAdd = new clsUserInfo
        {
            UserName = request.Mobile,
            PhoneNumber = request.Mobile,
            PhoneNumberConfirmed = true,
            InsertDateTime = now,
            LanguageId = ConstantKeys.PersianLanguageId,
            NationalityId = ConstantKeys.IranId,
            Email = $"{Guid.NewGuid()}@kardanico.ir",
            UserIdentity = new clsUserIdentity()
            {
                UserName = request.Mobile,
                Password = hashedUserPassword
            },
            UserInRoles = new List<clsUserInRole>()
            {
                new clsUserInRole()
                {
                    InsertDateTime = now,
                    RoleId = ConstantKeys.CustomerRoleId
                }
            }
        };
        _context.RegistrationByMobile.Remove(checkRegisterByMobile);
        var createUserResult = await _userManager.CreateAsync(userToAdd, userPassword);
        if (!createUserResult.Succeeded)
        {
            return result;
        }
        await _context.SaveChangesAsync();
        result.IsSuccess = true;
        // Send Username and Password via SMS to user
        return result;
    }
}