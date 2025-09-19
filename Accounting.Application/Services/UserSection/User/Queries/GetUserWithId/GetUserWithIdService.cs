using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserWithId;

public class GetUserWithIdService : IGetUserWithIdService
{
    private readonly IDataBaseContext _context;
    public GetUserWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetUserWithIdDto> GetUserWithId(RequestGetUserWithIdDto Request)
    {
        var qryUserInfo = _context.Users.Include(x => x.UserIdentity).Where(x => x.Id == Request.UserId)
            .Select(p => new ResultGetUserWithIdDto()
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
                lstUserInfoOtherCallNumber=p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetUserWithIdDto
                {
                    Name=item.Name,
                    Number=item.Number
                }).ToList(),
                lstUserInfoSocialNumber=p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetUserWithIdDto
                {
                    TypeId=item.TypeId,
                    Number=item.Number,
                }).ToList()
            }).AsQueryable();
        ResultGetUserWithIdDto userInfo = qryUserInfo.FirstOrDefault();
        return new ResultDto<ResultGetUserWithIdDto>
        {
            IsSuccess = true,
            Message = "The record found",
            Data = userInfo,
        };
    }
}