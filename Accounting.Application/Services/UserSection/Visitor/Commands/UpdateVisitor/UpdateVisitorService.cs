using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Commands.UpdateVisitor;
using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Commands.UpdateVisitor;

public class UpdateVisitorService: IUpdateVisitorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateVisitorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateVisitor(VisitorUpdateFrm request)
    {
        try
        {
            clsUserInfo userInfo = _context.Users.Where(x => x.Id == request.UserId).FirstOrDefault();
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
                userInfo.Email = request.Email != null
                    ? request.Email
                    : Guid.NewGuid()+"@racocar.com";
                userInfo.HasEmail = request.Email != null
                    ? true
                    : false;

                var currentOtherCallNumbers = _context.UserInfoOtherCallNumberses.Where(x => x.UserInfoId == request.UserId).ToList();
                if (currentOtherCallNumbers.Count != 0)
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
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}