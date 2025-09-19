using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.Identity;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;

public class GetAllCustomerService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IGetAllCustomerService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
    private string GetCustomerRole(List<AllCustomerRolesDto> lstCustomerRoles)
    {
        string strCustomerRoles = "";
        foreach (var item in lstCustomerRoles)
        {
            strCustomerRoles += item.RoleName.ToLower() + ",";
        }
        return strCustomerRoles;
    }
    private List<string> GetUserRole(Guid userId)
    {

        var result = _context.Users
            .Where(u => u.Id == userId)
            .SelectMany(t => t.UserInRoles)
            .Select(c => c.Role.Name).ToList();
        return result;

    }

    public class getRolesUser
    {
        public string RoleName { get; set; }
    }

    public class CurrentCurrencyForGetAllCustomerDto
    {
        public Guid ID { get; set; }
        public string CurrencyName { get; set; }
        public string Name { get; set; }
    }

    public ResultDto<List<ResultAllCustomersDto>> GetAllCustomer(RequestGetAllCustomersDto Request)
    {
        //var languageId = Guid.Parse(reqFrm.LanguageId);
        //var userId = Guid.Parse(reqFrm.UserId);
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        CurrentCurrencyForGetAllCustomerDto BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllCustomerDto
            {
                ID = x.ID,
                CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                x.BaseInfoTranslates.First(x => x.LanguageId == languageId).Name : x.Name,
            }).First(x => x.ID == CurrentCurrencyId);

        string CurrentCurrencyName = BaseInfo.CurrencyName;
        int rowsCount = 0;
        var userRoles = GetUserRole(userId);
        List<ResultAllCustomersDto> lstResultAllCustomers = new List<ResultAllCustomersDto>();
        if (Request.CustomerId != null)
        {
            var qryResultAllCustomers = _context.Users
                .Where(x => x.Id == Request.CustomerId).Include(p => p.UserIdentity)
                .Select(p => new ResultAllCustomersDto()
                {
                    CustomerId = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    BirthDate = p.BirthDate,
                    Email = p.Email,
                    Mobile = p.PhoneNumber,
                    DisplayName = p.DisplayName,
                    UserName = p.UserName,
                    IsActive = p.IsActive,
                    IsConfirm = p.IsConfirm,
                    NationalCode = p.NationalCode,
                    DefaultLanguageName = p.Language.Name,
                    Address = p.Address,
                    CreatorId = p.CreatorId,
                    CurrentCurrencyName = CurrentCurrencyName,
                    InsertDateTime = p.InsertDateTime,
                    lstCustomerRoles = p.UserInRoles
                        .Select(x => new AllCustomerRolesDto
                        {
                            RoleName = x.Role.Name,
                        }).ToList(),
                    lstCustomerGroups = p.UserInfoUserGroups
                        .Select(x => new AllCustomerGroupsDto
                        {
                            GroupName = x.UserGroup.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == languageId) != null ?
                                x.UserGroup.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == languageId).Name : x.UserGroup.Name
                        }).ToList(),
                    lstCustomerGuilds = p.UserInfoGuildses
                        .Select(x => new AllCustomerGuildsDto
                        {
                            GuildName = x.Guilds.GuildsTranslates.FirstOrDefault(g => g.LanguageId == languageId) != null ?
                                x.Guilds.GuildsTranslates.FirstOrDefault(g => g.LanguageId == languageId).Name : x.Guilds.Name
                        }).ToList(),
                    lstCustomerPlaceInfos = p.CustomerPlaceInfos
                        .Select(x => new AllCustomerPlaceInfoDto
                        {
                            PlaceName = x.Name,
                            IsCompany = x.CompanyInfo.EconomicCode != "" ? true : false
                        }).ToList(),

                    lstCreditLimits = p.CreditLimitForCustomers.Where(x => x.IsActive == true)
                        .Select(x => new CreditLimitForCustomerActiveForCustomerListDto
                        {
                            Amount = x.Amount,
                            IsCash = x.IsCash,
                        }).ToList(),
                    lstUserInfoOtherCallNumber = p.UserInfoOtherCallNumberses != null ? p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetAllCustomerDto
                    {
                        Name = item.Name,
                        Number = item.Number
                    }).ToList() : null,
                    lstUserInfoSocialNumber = p.UserInfoSocialNumbers != null ? p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetAllCustomerDto
                    {
                        TypeId = item.TypeId,
                        Number = item.Number,
                    }).ToList() : null
                }).AsEnumerable()
                .Select(p => new ResultAllCustomersDto()
                {
                    CustomerId = p.CustomerId,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    BirthDate = p.BirthDate,
                    Email = p.Email,
                    Mobile = p.Mobile,
                    DisplayName = p.DisplayName,
                    UserName = p.UserName,
                    IsActive = p.IsActive,
                    IsConfirm = p.IsConfirm,
                    NationalCode = p.NationalCode,
                    DefaultLanguageName = p.DefaultLanguageName,
                    Address = p.Address,
                    CreatorId = p.CreatorId,
                    InsertDateTime = p.InsertDateTime,
                    CurrentCurrencyName = p.CurrentCurrencyName,
                    lstCustomerRoles = p.lstCustomerRoles,
                    lstCustomerGroups = p.lstCustomerGroups,
                    lstCustomerGuilds = p.lstCustomerGuilds,
                    lstCreditLimits = p.lstCreditLimits,
                    lstUserInfoOtherCallNumber = p.lstUserInfoOtherCallNumber,
                    lstUserInfoSocialNumber = p.lstUserInfoSocialNumber,
                    strCustomerRoles = GetCustomerRole(p.lstCustomerRoles.Count == 0 ? new List<AllCustomerRolesDto>() : p.lstCustomerRoles),
                }).OrderByDescending(o => o.InsertDateTime).Where(x => x.CustomerId == Request.CustomerId);
            lstResultAllCustomers = qryResultAllCustomers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

            List<Guid?> lstCreatorIds = lstResultAllCustomers.Select(x => x.CreatorId).ToList();
            List<clsUserInfo> lstUserCreators = _context.Users.Where(x => lstCreatorIds.Contains(x.Id)).ToList();
            foreach (var item in lstResultAllCustomers)
            {
                foreach (var Creator in lstUserCreators)
                {
                    if (item.CreatorId == Creator.Id)
                    {

                        item.VisitorName = Creator.FirstName + " " + Creator.LastName;
                        break;
                    }
                }
            }
        }
        else
        {
            var qryResultAllCustomers = _context.Users.Where(x => x.CreatorId == userId || userRoles.Contains("Manager"))
                .Include(p => p.UserIdentity)
            .Select(p => new ResultAllCustomersDto()
            {
                CustomerId = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                BirthDate = p.BirthDate,
                Email = p.Email,
                Mobile = p.PhoneNumber,
                DisplayName = p.DisplayName,
                UserName = p.UserName,
                IsActive = p.IsActive,
                IsConfirm = p.IsConfirm,
                NationalCode = p.NationalCode,
                DefaultLanguageName = p.Language.Name,
                Address = p.Address,
                CreatorId = p.CreatorId,
                InsertDateTime = p.InsertDateTime,
                CurrentCurrencyName = CurrentCurrencyName,
                lstCustomerRoles = p.UserInRoles
                    .Select(x => new AllCustomerRolesDto
                    {
                        RoleName = x.Role.Name,
                    }).ToList(),
                lstCustomerGroups = p.UserInfoUserGroups
                    .Select(x => new AllCustomerGroupsDto
                    {
                        GroupName = x.UserGroup.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == languageId) != null ?
                            x.UserGroup.UserGroupTranslates.FirstOrDefault(u => u.LanguageId == languageId).Name : x.UserGroup.Name
                    }).ToList(),
                lstCustomerGuilds = p.UserInfoGuildses
                    .Select(x => new AllCustomerGuildsDto
                    {
                        GuildName = x.Guilds.GuildsTranslates.FirstOrDefault(g => g.LanguageId == languageId) != null ?
                            x.Guilds.GuildsTranslates.FirstOrDefault(g => g.LanguageId == languageId).Name : x.Guilds.Name
                    }).ToList(),
                lstCustomerPlaceInfos = p.CustomerPlaceInfos
                    .Select(x => new AllCustomerPlaceInfoDto
                    {
                        PlaceName = x.Name,
                        IsCompany = x.CompanyInfo.EconomicCode != "" ? true : false
                    }).ToList(),

                lstCreditLimits = p.CreditLimitForCustomers.Where(x => x.IsActive == true)
                    .Select(x => new CreditLimitForCustomerActiveForCustomerListDto
                    {
                        Amount = x.Amount,
                        IsCash = x.IsCash,
                    }).ToList(),
                lstUserInfoOtherCallNumber = p.UserInfoOtherCallNumberses != null ? p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetAllCustomerDto
                {
                    Name = item.Name,
                    Number = item.Number
                }).ToList() : null,
                lstUserInfoSocialNumber = p.UserInfoSocialNumbers != null ? p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetAllCustomerDto
                {
                    TypeId = item.TypeId,
                    Number = item.Number,
                }).ToList() : null
            }).AsEnumerable()
            .Select(p => new ResultAllCustomersDto()
            {
                CustomerId = p.CustomerId,
                CreatorId = p.CreatorId,
                FirstName = p.FirstName == null ? "" : p.FirstName,
                LastName = p.LastName == null ? "" : p.LastName,
                BirthDate = p.BirthDate,
                Email = p.Email,
                Mobile = p.Mobile,
                DisplayName = p.DisplayName,
                UserName = p.UserName,
                IsActive = p.IsActive,
                IsConfirm = p.IsConfirm,
                NationalCode = p.NationalCode,
                DefaultLanguageName = p.DefaultLanguageName,
                Address = p.Address,
                InsertDateTime = p.InsertDateTime,
                CurrentCurrencyName = p.CurrentCurrencyName,
                lstCustomerRoles = p.lstCustomerRoles,
                lstCustomerGroups = p.lstCustomerGroups,
                lstCustomerGuilds = p.lstCustomerGuilds,
                lstCreditLimits = p.lstCreditLimits,
                lstUserInfoOtherCallNumber = p.lstUserInfoOtherCallNumber,
                lstUserInfoSocialNumber = p.lstUserInfoSocialNumber,
                strCustomerRoles = GetCustomerRole(p.lstCustomerRoles.Count == 0 ? new List<AllCustomerRolesDto>() : p.lstCustomerRoles),
            }).OrderByDescending(o => o.InsertDateTime).Where(x => x.strCustomerRoles.Contains("customer"));
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue.Trim();
            /////////////////
            //if (strParameter.Length==0)
            //{
            //    lstResultAllCustomers = qryResultAllCustomers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.FirstName != null ? x.FirstName.Contains(strSearchValue) : false || x.LastName != null ? x.LastName.Contains(strSearchValue) : false
                    || (x.FirstName + x.LastName).Contains(strSearchValue.Replace(" ", ""))
                    || x.UserName != null ? x.UserName.Contains(strSearchValue) : false || (x.Mobile != null ? x.Mobile.Contains(strSearchValue) : false)
                    || (x.NationalCode != null ? x.NationalCode.Contains(strSearchValue) : false) || (x.Address != null ? x.Address.Contains(strSearchValue) : false)
                    || (x.Email != null ? x.Email.Contains(strSearchValue) : false));
                lstResultAllCustomers = qryResultAllCustomers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                List<Guid?> lstCreatorIds = lstResultAllCustomers.Select(x => x.CreatorId).ToList();
                List<clsUserInfo> lstUserCreators = _context.Users.Where(x => lstCreatorIds.Contains(x.Id)).ToList();
                foreach (var item in lstResultAllCustomers)
                {
                    foreach (var Creator in lstUserCreators)
                    {
                        if (item.CreatorId == Creator.Id)
                        {

                            item.VisitorName = Creator.FirstName + " " + Creator.LastName;
                            break;
                        }
                    }
                }
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "fullname":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.FirstName.Contains(strSearchValue) || x.LastName.Contains(strSearchValue)
                                    || (x.FirstName + x.LastName).Contains(strSearchValue.Replace(" ", "")));
                                break;
                            }
                        case "firstname":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.FirstName != null ? x.FirstName.Contains(strSearchValue) : false);
                                break;
                            }
                        case "lastname":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.LastName != null ? x.LastName.Contains(strSearchValue) : false);
                                break;
                            }
                        case "username":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.UserName != null ? x.UserName.Contains(strSearchValue) : false);
                                break;
                            }
                        case "moblie":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.Mobile != null ? x.Mobile.Contains(strSearchValue) : false);
                                break;
                            }
                        case "nationalcode":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.NationalCode != null ? x.NationalCode.Contains(strSearchValue) : false);
                                break;
                            }
                        case "active":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.IsActive == true);
                                break;
                            }
                        case "deactive":
                            {

                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.IsActive == false);
                                break;
                            }
                        case "email":
                            {
                                qryResultAllCustomers = qryResultAllCustomers.Where(x => x.Email != null ? x.Email.Contains(strSearchValue) : false);
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstResultAllCustomers = qryResultAllCustomers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                List<Guid?> lstCreatorIds = lstResultAllCustomers.Select(x => x.CreatorId).ToList();
                List<clsUserInfo> lstUserCreators = _context.Users.Where(x => lstCreatorIds.Contains(x.Id)).ToList();
                foreach (var item in lstResultAllCustomers)
                {
                    foreach (var Creator in lstUserCreators)
                    {
                        if (item.CreatorId == Creator.Id)
                        {

                            item.VisitorName = Creator.FirstName + " " + Creator.LastName;
                            break;
                        }
                    }
                }
            }
        }
        return new ResultDto<List<ResultAllCustomersDto>>
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = lstResultAllCustomers,
            ListCount = rowsCount
        };
    }
}