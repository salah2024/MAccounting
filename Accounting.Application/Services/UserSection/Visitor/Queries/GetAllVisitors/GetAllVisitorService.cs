using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitor;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.VisitorSection.Visitor.Queries.GetAllVisitors;

public class GetAllVisitorService : IGetAllVisitorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllVisitorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private string GetVisitorRole(List<AllVisitorRolesDto> lstVisitorRoles)
    {
        string strVisitorRoles = "";
        foreach (var item in lstVisitorRoles)
        {
            strVisitorRoles += item.RoleName.ToLower() + ",";
        }
        return strVisitorRoles;
    }

    public ResultDto<List<ResultAllVisitorsDto>> GetAllVisitor(RequestGetAllVisitorsDto Request)
    {
        int rowsCount = 0;
        List<ResultAllVisitorsDto> lstResultAllVisitors = new List<ResultAllVisitorsDto>();
        var qryResultAllVisitors = _context.Users.OrderByDescending(o => o.InsertDateTime).Include(p => p.UserIdentity)
            .Select(p => new ResultAllVisitorsDto()
            {
                VisitorId = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                BirthDate = p.BirthDate,
                Email = p.Email,
                Mobile = p.PhoneNumber,
                DisplayName = p.DisplayName,
                UserName = p.UserIdentity.UserName,
                IsActive = p.IsActive,
                IsLoginApp = p.IsLoginApp,
                NationalCode = p.NationalCode,
                DefaultLanguageName = p.Language.Name,
                Address = p.Address,
                NumberOfRegisteredCustomer = _context.Users.Count(x=>x.CreatorId == p.Id),
                lstVisitorRoles = p.UserInRoles
                    .Select(x => new AllVisitorRolesDto
                    {
                        RoleName = x.Role.Name,
                    }).ToList(),
                lstVisitorGroups = p.UserInfoUserGroups
                    .Select(x => new AllVisitorGroupsDto
                    {
                        GroupName = x.UserGroup.Name,
                    }).ToList(),
                lstVisitorGuilds = p.UserInfoGuildses
                    .Select(x => new AllVisitorGuildsDto
                    {
                        GuildName = x.Guilds.Name,
                    }).ToList(),
                lstUserInfoOtherCallNumber = p.UserInfoOtherCallNumberses != null ? p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetAllVisitorDto
                {
                    Name = item.Name,
                    Number = item.Number
                }).ToList() : null,
                lstUserInfoSocialNumber = p.UserInfoSocialNumbers != null ? p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetAllVisitorDto
                {
                    TypeId = item.TypeId,
                    Number = item.Number,
                }).ToList() : null
            }).AsEnumerable()
            .Select(p => new ResultAllVisitorsDto()
            {
                VisitorId = p.VisitorId,
                FirstName = p.FirstName,
                LastName = p.LastName,
                BirthDate = p.BirthDate,
                Email = p.Email,
                Mobile = p.Mobile,
                DisplayName = p.DisplayName,
                UserName = p.UserName,
                IsActive = p.IsActive,
                IsLoginApp = p.IsLoginApp,
                NationalCode = p.NationalCode,
                DefaultLanguageName = p.DefaultLanguageName,
                Address = p.Address,
                lstVisitorRoles = p.lstVisitorRoles,
                lstVisitorGroups = p.lstVisitorGroups,
                lstVisitorGuilds = p.lstVisitorGuilds,
                lstUserInfoOtherCallNumber = p.lstUserInfoOtherCallNumber,
                lstUserInfoSocialNumber = p.lstUserInfoSocialNumber,
                NumberOfRegisteredCustomer = p.NumberOfRegisteredCustomer,
                strVisitorRoles = GetVisitorRole(p.lstVisitorRoles.Count == 0 ? new List<AllVisitorRolesDto>() : p.lstVisitorRoles),
            }).Where(x => x.strVisitorRoles.Contains("visitor"));


        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue.Trim();
        /////////////////
        //if (strParameter.Length==0)
        //{
        //    lstResultAllVisitors = qryResultAllVisitors.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        //}
        //else 
        if (strParameter.Contains("All") || strParameter[0] == "")
        {
            qryResultAllVisitors = qryResultAllVisitors.Where(x => x.FirstName.Contains(strSearchValue) || x.LastName.Contains(strSearchValue)
                || (x.FirstName + x.LastName).Contains(strSearchValue.Replace(" ", ""))
                || x.UserName.Contains(strSearchValue) || (x.Mobile != null ? x.Mobile.Contains(strSearchValue) : false)
                || (x.NationalCode != null ? x.NationalCode.Contains(strSearchValue) : false) || x.Address.Contains(strSearchValue)
                || (x.Email != null ? x.Email.Contains(strSearchValue) : false));
            //qryResultAllVisitors = qryResultAllVisitors.Where(x => x.IsActive == true);
            lstResultAllVisitors = qryResultAllVisitors.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }
        else
        {
            foreach (var item in strParameter)
            {
                switch (item.ToLower())
                {
                    case "fullname":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.FirstName.Contains(strSearchValue) || x.LastName.Contains(strSearchValue)
                            || (x.FirstName + x.LastName).Contains(strSearchValue.Replace(" ", "")));
                        break;
                    }
                    case "firstname":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.FirstName.Contains(strSearchValue));
                        break;
                    }
                    case "lastname":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.LastName.Contains(strSearchValue));
                        break;
                    }
                    case "username":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.UserName.Contains(strSearchValue));
                        break;
                    }
                    case "moblie":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.Mobile!=null? x.Mobile.Contains(strSearchValue):false);
                        break;
                    }
                    case "nationalcode":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.NationalCode!=null? x.NationalCode.Contains(strSearchValue):false);
                        break;
                    }
                    case "active":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.IsActive == true);
                        break;
                    }
                    case "deactive":
                    {

                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.IsActive == false);
                        break;
                    }
                    case "email":
                    {
                        qryResultAllVisitors = qryResultAllVisitors.Where(x => x.Email!=null? x.Email.Contains(strSearchValue):false);
                        break;
                    }
                    default:
                        break;
                }
            }
            lstResultAllVisitors = qryResultAllVisitors.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }

        return new ResultDto<List<ResultAllVisitorsDto>>
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstResultAllVisitors,
            ListCount = rowsCount
        };
    }
}