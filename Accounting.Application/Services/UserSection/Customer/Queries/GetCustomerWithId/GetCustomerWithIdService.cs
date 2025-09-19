using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;

public class GetCustomerWithIdService : IGetCustomerWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCustomerWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetCustomerWithIdDto> GetCustomerWithId(RequestGetCustomerWithIdDto Request)
    {
        try
        {
            ResultGetCustomerWithIdDto userInfo = _context.Users.Include(x => x.UserIdentity).Include(x=>x.UserPercentOffs)
                .Where(x => x.Id == Request.CustomerId)
                .Select(p => new ResultGetCustomerWithIdDto()
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Mobile = p.PhoneNumber,
                    Gender = p.Gender,
                    NationalityId = p.NationalityId,
                    LanguageId = p.LanguageId,
                    NationalCode = p.NationalCode,
                    UserName = p.UserIdentity.UserName,
                    BirthDate = p.BirthDate,
                    DisplayName = p.DisplayName,
                    Email = p.Email,
                    Address = p.Address,
                    PercentOff = p.UserPercentOffs.FirstOrDefault() == null ? 0 : p.UserPercentOffs.FirstOrDefault().PercentOff,
                    lstGuilds = p.UserInfoGuildses.Select(x => x.ID).ToList(),
                    lstUserInfoOtherCallNumber = p.UserInfoOtherCallNumberses != null ?
                        p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetCustomerWithIdDto
                        {
                            Name = item.Name,
                            Number = item.Number,
                            PostTypeId = item.PostId
                        }).ToList() : null,
                    lstUserInfoSocialNumber = p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetCustomerWithIdDto
                    {
                        TypeId = item.TypeId,
                        Number = item.Number,
                    }).ToList()
                }).FirstOrDefault();

            return new ResultDto<ResultGetCustomerWithIdDto>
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

            return new ResultDto<ResultGetCustomerWithIdDto>
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetCustomerWithIdDto(),
            };
        }
    }
}