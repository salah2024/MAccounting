using System.Globalization;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterByMobile;
using Accounting.Common.Dto;
using Accounting.Common.Senders.Sms;
using Accounting.Domain.Entities.UserManager;
using Kavenegar.Core.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Nancy.Security;
using Newtonsoft.Json;
using System.Text;
using Accounting.Common.Helpers;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterByMobile;

public class RegisterByMobileService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService,
    IApplicationUserManager userManager) : IRegisterByMobileService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IApplicationUserManager _userManager = userManager;
    private const bool IsDevelopment = true;

    public async Task<ResultDto<ResultRegisterByMobileDto>> ExecuteAsync(RequestRegisterByMobileDto request)
    {
        var result = new ResultDto<ResultRegisterByMobileDto>
        {
            Data = new()
        };
        string? activationCode = default;
        DateTime codeExpiryUtc = default;
        Guid randomToken = default;
        if (_httpContextAccessor.HttpContext!.User.IsAuthenticated())
        {
            result.Message = "First logout then register";
            return result;
        }
        if (await _context.Users
            .Where(x => x.PhoneNumberConfirmed)
            .AnyAsync(x => x.PhoneNumber == request.Mobile))
        {
            result.Message = "This mobile is registered before! please login";
            return result;
        }

        var checkUserRegister = await _context.RegistrationByMobile
            .FirstOrDefaultAsync(x => x.Mobile == request.Mobile);
        if (checkUserRegister is null)
        {
            var now = _dateTimeService.GetDateTimeNow();
            var registerByMobileToAdd = new clsRegistrationByMobile
            {
                InsertDateTime = now,
                CodeSendAtUtc = DateTime.UtcNow,
                ActivationCode = Random.Shared.Next(1, 999999).ToString().PadLeft(6, '0'),
                Mobile = request.Mobile,
                RandomToken = Guid.NewGuid()
            };
            _context.RegistrationByMobile.Add(registerByMobileToAdd);
            if (IsDevelopment)
            {
                activationCode = registerByMobileToAdd.ActivationCode;
            }
            else
            {
                await KaveNegar.SendSmsAsync(request.Mobile, "Login", registerByMobileToAdd.ActivationCode);
            }

            codeExpiryUtc = registerByMobileToAdd.CodeSendAtUtc.AddMinutes(2);
            randomToken = registerByMobileToAdd.RandomToken;
        }
        await _context.SaveChangesAsync();

        var data = new
        {
            ActivationCode = activationCode,
            CodeExpiryUtc = codeExpiryUtc,
            Mobile = request.Mobile
        };
        var dataInJson = JsonConvert.SerializeObject(data);
        var dataInBytes = Encoding.UTF8.GetBytes(dataInJson);
        var dataIn64String = Convert.ToBase64String(dataInBytes);
        result.Data.DataInBase64 = dataIn64String;

        var dataToMakeToken = $"{request.Mobile}";
        result.Data.Token = dataToMakeToken.EncryptString();
        result.IsSuccess = true;
        return result;
    }
}