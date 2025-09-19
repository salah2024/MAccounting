using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithIdIraq;

public class GetCustomerWithIdIraqService(IDataBaseContext context) : IGetCustomerWithIdIraqService
{
    private readonly IDataBaseContext _context = context;

    public ResultDto<ResultGetCustomerWithIdIraqDto> GetCustomerWithIdIraq(RequestGetCustomerWithIdIraqDto Request)
    {
        ResultGetCustomerWithIdIraqDto? userInfo = _context.Users.Include(x => x.UserIdentity).Include(x => x.UserPercentOffs)
            .Where(x => x.Id == Request.CustomerId)
            .Select(p => new ResultGetCustomerWithIdIraqDto()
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
                    p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetCustomerWithIdIraqDto
                    {
                        Name = item.Name,
                        Number = item.Number,
                        PostTypeId = item.PostId
                    }).ToList() : null,
                lstUserInfoSocialNumber = p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetCustomerWithIdIraqDto
                {
                    TypeId = item.TypeId,
                    Number = item.Number,
                }).ToList()
            }).FirstOrDefault();

        return new ResultDto<ResultGetCustomerWithIdIraqDto>
        {
            IsSuccess = true,
            Message = "The record found",
            Data = userInfo,
        };
    }
}