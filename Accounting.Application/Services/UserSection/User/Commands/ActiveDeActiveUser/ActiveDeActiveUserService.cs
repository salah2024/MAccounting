using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.ActiveDeActiveUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.UpdateUser;

public class ActiveDeActiveUserService: IActiveDeActiveUserService
{
    private readonly IDataBaseContext _context;
    public ActiveDeActiveUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto ActiveDeActiveUser(ActiveDeActiveUserFrm request)
    {
        clsUserInfo userInfo = _context.Users.Where(x => x.Id == request.UserId).FirstOrDefault();
        if (userInfo != null)
        {
            userInfo.IsActive = !userInfo.IsActive;
            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = "update was done correctly",
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = true,
                Message = "can not find user",
            };
        }
    }
}