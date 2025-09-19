using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterUserByAdminMobile;
using Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminMobile;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserByAdminMobile;

public class RegisterUserByAdminMobileService: IRegisterUserByAdminMobileService
{
    private readonly IDataBaseContext _context;
    public RegisterUserByAdminMobileService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto RegisterUserByAdminMobile(RegisterUserByAdminMobileFrm request)
    {
        clsUserInfo CurrentUserInfo = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
        CurrentUserInfo.PhoneNumber = request.Mobile;
        _context.SaveChanges();

        string strMessage = "insert was done correctly";
        return new ResultDto
        {
            IsSuccess = true,
            Message = strMessage,
        };
    }
}