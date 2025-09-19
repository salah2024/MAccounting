using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorWithId;

public class GetVisitorWithIdService : IGetVisitorWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetVisitorWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetVisitorWithIdDto> GetVisitorWithId(RequestGetVisitorWithIdDto Request)
    {
        try
        {
            ResultGetVisitorWithIdDto userInfo = _context.Users.Include(x => x.UserIdentity).Where(x => x.Id == Request.VisitorId)
                .Select(p => new ResultGetVisitorWithIdDto()
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Mobile = p.PhoneNumber,
                    Gender = p.Gender,
                    IsLoginApp = p.IsLoginApp,
                    NationalityId = p.NationalityId,
                    LanguageId = p.LanguageId,
                    NationalCode = p.NationalCode,
                    UserName = p.UserIdentity.UserName,
                    BirthDate = p.BirthDate,
                    DisplayName = p.DisplayName,
                    Email = p.Email,
                    Address = p.Address,
                    lstUserInfoOtherCallNumber = p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetVisitorWithIdDto
                    {
                        Name = item.Name,
                        Number = item.Number
                    }).ToList(),
                    lstUserInfoSocialNumber = p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetVisitorWithIdDto
                    {
                        TypeId = item.TypeId,
                        Number = item.Number,
                    }).ToList()
                }).FirstOrDefault();

            return new ResultDto<ResultGetVisitorWithIdDto>
            {
                IsSuccess = true,
                Message = "The record found",
                Data = userInfo,
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultGetVisitorWithIdDto>
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetVisitorWithIdDto(),
            };
        }
    }
}