using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserAllDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetails;

public class GetUserAllDetailsService: IGetUserAllDetailsService
{
    private readonly IDataBaseContext _context;

    public GetUserAllDetailsService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultUserAllDetailsDto> GetUserAllDetails(RequestGetUserAllDetailsDto Request)
    {
        var qryResultAllUsers = _context.Users.Include(p => p.UserIdentity)
                .Include(p => p.UserInRoles).Where(x => x.Id==Request.UserId)
                .Select(p => new ResultUserAllDetailsDto()
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    BirthDate = p.BirthDate,
                    Email = p.Email,
                    Mobile = p.PhoneNumber,
                    DisplayName = p.DisplayName,
                    UserName = p.UserIdentity.UserName,
                    IsActive = p.IsActive,
                    NationalCode = p.NationalCode,
                    PercentOff = _context.UserPercentOffs.Where(x => x.UserInfoId == Request.UserId).FirstOrDefault().PercentOff,
                    GenderTitle = p.Gender == true ? "Male" : "Female",
                    //UserGroupName=p.UserGroup.Name,
                    DefaultLanguageName=p.Language.Name,
                    lstUserRoles = _context.UserInRoles.Include(x => x.Role)
                        .Where(x => x.UserId == p.Id)
                        .Select(x => new AllUserRolesForDetailsDto
                        {
                            RoleName = x.Role.Name,
                        }).ToList(),

                    lstGuilds = _context.UserInfoGuildses.Include(x => x.Guilds)
                        .Where(x => x.UserInfoId == p.Id)
                        .Select(x => new AllUserGuildsForDetailsDto
                        {
                            GuildName = x.Guilds.Name,
                        }).ToList(),

                    lstCreditLimits = _context.CreditLimitForCustomers
                        .Where(x => x.UserInfoId == p.Id && x.IsActive==true)
                        .Select(x => new CreditLimitForCustomerActiveForDetailsDto
                        {
                            Amount = x.Amount,
                            //Date = x.Date,
                            IsCash = x.IsCash,
                        }).ToList(),

                    lstCustomerPlaceInfos = _context.CustomerPlaceInfo.Include(x => x.CompanyInfo)
                        .Where(x => x.UserInfoId == p.Id)
                        .Select(x => new AllCustomerPlaceInfoForDetailsDto
                        {
                            Name=x.Name,
                            Lang=x.Lang,
                            Lat=x.Lat,
                            Phone=x.Phone,
                            PostalCode=x.PostalCode,
                            RouteName = x.Route.Name,
                            AreaName = x.Route.Area.Name,
                            CityName = x.Route.Area.ProvinceCity.Name,
                            ProvinceName = _context.ProvinceCities.Where(z => z.ID == x.Route.Area.ProvinceCity.ParentId).FirstOrDefault().Name,
                            CountryName = _context.ProvinceCities.Where(k => k.ID == (_context.ProvinceCities.Where(z => z.ID == x.Route.Area.ProvinceCity.ParentId)
                                .FirstOrDefault().ParentId)).FirstOrDefault().Name,
                            Address=x.Address,
                            CompanyInfo= new CustomerPlaceInfoCompanyInfoForDetailsDto
                            {
                                EconomicCode = x.CompanyInfo.EconomicCode,
                                NationalCode = x.CompanyInfo.NationalCode,
                                RegisterCode = x.CompanyInfo.RegisterCode
                            },
                        }).ToList(),
                }).AsQueryable();
        ResultUserAllDetailsDto ResultUserAllDetails = qryResultAllUsers.FirstOrDefault();
        return new ResultDto<ResultUserAllDetailsDto>
        {
            IsSuccess = true,
            Message = "The record found",
            Data = ResultUserAllDetails,
        };
    }
}