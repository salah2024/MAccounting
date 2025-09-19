using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Commands.UpdateCustomer;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Commands.UpdateCustomer;

public class UpdateCustomerService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IUpdateCustomerService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto UpdateCustomer(CustomerUpdateFrm request)
    {
        clsUserInfo? userInfo = _context.Users.Where(x => x.Id == request.UserId).FirstOrDefault();
        if (userInfo != null)
        {
            userInfo.FirstName = request.FirstName;
            userInfo.LastName = request.LastName;
            userInfo.Email = request.Email;
            userInfo.Gender = request.Gender;
            userInfo.DisplayName = request.DisplayName;
            userInfo.BirthDate = request.BirthDate;
            userInfo.PhoneNumber = request.Mobile;
            userInfo.LanguageId = request.LanguageId;
            userInfo.Address = request.Address;
            userInfo.UpdateDateTime = _now;
            userInfo.UpdaterId = _userId;
            userInfo.Email = request.Email != null
                ? request.Email
                : Guid.NewGuid() + "@racocar.com";
            userInfo.HasEmail = request.Email != null
                ? true
                : false;

            var currentOtherCallNumbers = _context.UserInfoOtherCallNumberses.Where(x => x.UserInfoId == request.UserId).ToList();
            if (request.lstOtherCallNumbers != null)
            {
                if (currentOtherCallNumbers.Count != 0)
                {
                    foreach (var item in currentOtherCallNumbers)
                    {
                        item.IsDeleted = true;
                        item.RemoveDateTime = _now;
                        item.DeleterId = _userId;
                    }
                }
            }
            if (request.lstOtherCallNumbers != null)
            {
                foreach (var item in request.lstOtherCallNumbers)
                {
                    clsUserInfoOtherCallNumbers userInfoOtherCallNumbers = new clsUserInfoOtherCallNumbers
                    {
                        UserInfoId = request.UserId,
                        Name = item.Name,
                        Number = item.Number,
                        PostId = item.PostId,
                        InsertDateTime = _now,
                        CreatorId = _userId
                    };
                    _context.UserInfoOtherCallNumberses.Add(userInfoOtherCallNumbers);
                }
            }
            var currentSocialNumbers = _context.UserInfoSocialNumbers.Where(x => x.UserInfoId == request.UserId).ToList();
            if (request.lstSocialNumbers != null)
            {
                if (currentSocialNumbers.Count != 0)
                {
                    foreach (var item in currentSocialNumbers)
                    {
                        item.IsDeleted = true;
                        item.RemoveDateTime = _now;
                        item.DeleterId = _userId;
                    }
                }
            }
            if (request.lstSocialNumbers != null)
            {
                foreach (var item in request.lstSocialNumbers)
                {
                    clsUserInfoSocialNumber userInfoSocialNumber = new clsUserInfoSocialNumber
                    {
                        UserInfoId = request.UserId,
                        TypeId = item.TypeId,
                        Number = item.Number,
                        InsertDateTime = _now,
                        CreatorId = _userId
                    };
                    _context.UserInfoSocialNumbers.Add(userInfoSocialNumber);
                }
            }

            var CurrentuserPercentOff = _context.UserPercentOffs.Where(x => x.UserInfoId == userInfo.Id).FirstOrDefault();
            if (CurrentuserPercentOff != null)
            {
                if (CurrentuserPercentOff.PercentOff != request.PercentOff)
                {
                    CurrentuserPercentOff.IsDeleted = true;
                    CurrentuserPercentOff.RemoveDateTime = DateTime.Now;
                    clsUserPercentOff userPercentOff = new clsUserPercentOff
                    {
                        UserInfoId = userInfo.Id,
                        PercentOff = request.PercentOff,
                        InsertDateTime = _now,
                        CreatorId = _userId
                    };
                    _context.UserPercentOffs.Add(userPercentOff);
                }
            }
            else
            {
                clsUserPercentOff userPercentOff = new clsUserPercentOff
                {
                    UserInfoId = userInfo.Id,
                    PercentOff = request.PercentOff,
                    InsertDateTime = _now,
                    CreatorId = _userId
                };
                _context.UserPercentOffs.Add(userPercentOff);
            }
            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = ConstantKeys.UpdateDoneSuccessfully, //"update was done correctly",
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