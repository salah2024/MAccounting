using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.UpdateUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.UpdateUser;

public class UpdateUserService: IUpdateUserService
{
    private readonly IDataBaseContext _context;
    public UpdateUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateUser(UserUpdateFrm request)
    {
        clsUserInfo userInfo = _context.Users.Where(x => x.Id == request.UserId).FirstOrDefault();
        if (userInfo != null)
        {
            userInfo.FirstName = request.FirstName;
            userInfo.LastName = request.LastName;
            userInfo.Gender = request.Gender;
            userInfo.DisplayName = request.DisplayName;
            userInfo.BirthDate = request.BirthDate;
            userInfo.PhoneNumber = request.Mobile;
            userInfo.LanguageId = request.LanguageId;
            userInfo.Address = request.Address;
            userInfo.Email = request.Email != null
                ? request.Email
                : Guid.NewGuid()+"@racocar.com";
            userInfo.HasEmail = request.Email != null
                ? true
                : false;

            var currentOtherCallNumbers = _context.UserInfoOtherCallNumberses.Where(x => x.UserInfoId==request.UserId).ToList();
            if (currentOtherCallNumbers.Count!=0)
            {
                foreach (var item in currentOtherCallNumbers)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = DateTime.Now;
                }
            }
            if (request.lstOtherCallNumbers != null)
            {
                foreach (var item in request.lstOtherCallNumbers)
                {
                    clsUserInfoOtherCallNumbers userInfoOtherCallNumbers = new clsUserInfoOtherCallNumbers
                    {
                        Name = item.Name,
                        Number = item.Number,
                        UserInfoId=userInfo.Id
                    };
                    _context.UserInfoOtherCallNumberses.Add(userInfoOtherCallNumbers);
                }
            }
            var currentSocialNumbers = _context.UserInfoSocialNumbers.Where(x => x.UserInfoId == request.UserId).ToList();
            if (currentSocialNumbers.Count != 0)
            {
                foreach (var item in currentSocialNumbers)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = DateTime.Now;
                }
            }
            if (request.lstSocialNumbers != null)
            {
                foreach (var item in request.lstSocialNumbers)
                {
                    clsUserInfoSocialNumber userInfoSocialNumber = new clsUserInfoSocialNumber
                    {
                        TypeId = item.TypeId,
                        Number = item.Number,
                        UserInfoId=userInfo.Id
                    };
                    _context.UserInfoSocialNumbers.Add(userInfoSocialNumber);
                }
            }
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