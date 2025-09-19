using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllUserWithRoles;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUsersWithRoles;

public class GetAllUserWithRolesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllUserWithRolesService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultAllUsersDto>> GetAllUserWithRoles(RequestGetAllUsersWithRolesDto Request)
    {
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        CurrentCurrencyForGetAllCustomerDto BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllCustomerDto
            {
                ID = x.ID,
                CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                x.BaseInfoTranslates.Single(x => x.LanguageId == languageId).Name : x.Name,
            }).Single(x => x.ID == CurrentCurrencyId);
        string CurrentCurrencyName = BaseInfo.CurrencyName;

        int rowsCount = 0;
        List<ResultAllUsersDto> lstResultAllUsers = new List<ResultAllUsersDto>();
        var qryResultAllUsers = _context.Users.OrderByDescending(o => o.InsertDateTime).Include(p => p.UserIdentity)
            .Include(p => p.UserInRoles).Select(p => new ResultAllUsersDto()
            {
                UserId = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                BirthDate = p.BirthDate,
                Email = p.Email,
                Mobile = p.PhoneNumber,
                DisplayName = p.DisplayName,
                UserName = p.UserIdentity.UserName,
                IsActive = p.IsActive,
                NationalCode = p.NationalCode,
                DefaultLanguageName = p.Language.Name,
                Address = p.Address,
                lstUserRoles = p.UserInRoles
                    .Select(x => new AllUserRolesDto
                    {
                        RoleName = x.Role.Name,
                    }).ToList(),
                lstUserGroups = p.UserInfoUserGroups
                    .Select(x => new AllUserGroupsDto
                    {
                        GroupName = x.UserGroup.Name,
                    }).ToList(),
                lstUserInfoOtherCallNumber = p.UserInfoOtherCallNumberses != null ? p.UserInfoOtherCallNumberses.Select(item => new UserInfoOtherCallNumberForGetAllUserWithRolesDto
                {
                    Name = item.Name,
                    Number = item.Number
                }).ToList() : null,
                lstUserInfoSocialNumber = p.UserInfoSocialNumbers != null ? p.UserInfoSocialNumbers.Select(item => new UserInfoSocialNumberForGetAllUserWithRolesDto
                {
                    TypeId = item.TypeId,
                    Number = item.Number,
                }).ToList() : null
                //  lstUserGuilds = _context.UserInfoGuildses.Include(x => x.Guilds)
                //.Where(x => x.UserInfoId == p.ID && x.IsDeleted == false)
                //.Select(x => new AllUserGuildsDto
                //{
                //    GuildName = x.Guilds.Name,
                //}).ToList(),
                //  lstCustomerPlaceInfos = _context.CustomerPlaceInfos.Include(x => x.CompanyInfo)
                //.Where(x => x.UserInfoId == p.ID && x.IsDeleted == false)
                //.Select(x => new AllCustomerPlaceInfoDto
                //{
                //    PlaceName = x.Name,
                //    IsCompany = x.CompanyInfo.EconomicCode != "" ? true : false
                //}).ToList(),

                // lstCreditLimits = _context.CreditLimitForCustomers
                //.Where(x => x.UserInfoId == p.ID && x.IsActive == true && x.IsDeleted == false)
                //.Select(x => new CreditLimitForCustomerActiveForUserListDto
                //{
                //    Amount = x.Amount,
                //    //Date = x.Date,
                //    IsCash = x.IsCash,
                //}).ToList(),
            }).AsQueryable();
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue.Trim();
        /////////////////
        //if (strParameter.Length==0)
        //{
        //    lstResultAllUsers = qryResultAllUsers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        //}
        //else 
        if (strParameter.Contains("All") || strParameter[0] == "")
        {
            qryResultAllUsers = qryResultAllUsers.Where(x => x.FirstName.Contains(strSearchValue) || x.LastName.Contains(strSearchValue)
                || (x.FirstName + x.LastName).Contains(strSearchValue.Replace(" ", ""))
                || x.UserName.Contains(strSearchValue) || (x.Mobile != null ? x.Mobile.Contains(strSearchValue) : false)
                || (x.NationalCode != null ? x.NationalCode.Contains(strSearchValue) : false) || x.Address.Contains(strSearchValue)
                || (x.Email != null ? x.Email.Contains(strSearchValue) : false));
            lstResultAllUsers = qryResultAllUsers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }
        else
        {
            foreach (var item in strParameter)
            {
                switch (item.ToLower())
                {
                    case "fullname":
                        {

                            qryResultAllUsers = qryResultAllUsers.Where(x => x.FirstName.Contains(strSearchValue) || x.LastName.Contains(strSearchValue)
                                || (x.FirstName + x.LastName).Contains(strSearchValue.Replace(" ", "")));
                            break;
                        }
                    case "firstname":
                        {

                            qryResultAllUsers = qryResultAllUsers.Where(x => x.FirstName.Contains(strSearchValue));
                            break;
                        }
                    case "lastname":
                        {

                            qryResultAllUsers = qryResultAllUsers.Where(x => x.LastName.Contains(strSearchValue));
                            break;
                        }
                    case "username":
                        {

                            qryResultAllUsers = qryResultAllUsers.Where(x => x.UserName.Contains(strSearchValue));
                            break;
                        }
                    case "moblie":
                        {

                            qryResultAllUsers = qryResultAllUsers.Where(x => x.Mobile != null ? x.Mobile.Contains(strSearchValue) : false);
                            break;
                        }
                    case "nationalcode":
                        {

                            qryResultAllUsers = qryResultAllUsers.Where(x => x.NationalCode != null ? x.NationalCode.Contains(strSearchValue) : false);
                            break;
                        }
                    case "address":
                        {
                            qryResultAllUsers = qryResultAllUsers.Where(x => x.Address.Contains(strSearchValue));
                            break;
                        }
                    case "email":
                        {
                            qryResultAllUsers = qryResultAllUsers.Where(x => x.Email != null ? x.Email.Contains(strSearchValue) : false);
                            break;
                        }
                    default:
                        break;
                }
            }
            lstResultAllUsers = qryResultAllUsers.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }

        List<Guid> lstUsersId = lstResultAllUsers.Select(x => x.UserId).ToList();
        List<Guid?> lstUsersIdNullable = new List<Guid?>();
        foreach (var item in lstUsersId)
        {
            lstUsersIdNullable.Add(item);
        }

        var qryDocumentDetails = _context.DocumentDetailses.Where(x => lstUsersIdNullable.Contains(x.UserInfoId)).AsQueryable();

        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("5EEBE03A-F89B-4E92-9C29-9B40E1D30A89")); // اسناد پرداختنی
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("3B13EE4C-479C-4D0C-B4E5-08641D70552C")); // اسناد در جریان وصول
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("670BE112-2699-4795-BF41-A9E0C3B757D1")); // اسناد دریافتنی صندوق
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("a6a33862-0b07-4a51-b7b2-a6eb87ad0a8f")); // موجودی کالا
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("0353bc07-6778-4460-a444-4db3963bbf34")); // فروش
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("7f05d7d7-168c-4d2e-a192-65ea8ca2de4b")); // تخفیفات نقدی فروش
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("6C7E8187-F42F-48D3-B455-482B8554D1EC")); //بیمه پرداختنی20درصد
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("5674F374-A3BE-4486-90F4-66E72B32F0EC")); //بیمه پرداختنی3درصد
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("4CE655E0-4ECD-4FED-9D4F-FF92336E0EE1")); //هزینه پورسانت
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("86E07293-D475-4E3B-A3A9-0179194CD869")); //هزینه پورسانت محاسبه شده
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("FA05EA20-E790-4798-9D27-A6154016D290")); //هزینه ایاب و ذهاب برون شهری ویزیتور
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("13126DEE-8BCC-4437-9319-0C7D4AFC62BE")); // چکهای امانی ما نزد دیگران 
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("D94E5ED6-62DA-411E-A72A-7FC6A1DDF878"));//طرف حسابهای انتظامی به عهده شرکت

        var lstGetAllPersonsAccount = qryDocumentDetails.ToList();
        decimal dAllDebtor = 0;
        decimal dAllCreditor = 0;

        foreach (var item in lstResultAllUsers)
        {
            dAllDebtor = lstGetAllPersonsAccount.Where(x => x.UserInfoId == item.UserId).Sum(x => x.DebtorAmount);
            dAllCreditor = lstGetAllPersonsAccount.Where(x => x.UserInfoId == item.UserId).Sum(x => x.CreditorAmount);
            decimal DifferenceAmount = dAllDebtor - dAllCreditor;
            string strDiagnosis = "";
            if (DifferenceAmount < 0)
            {
                DifferenceAmount *= -1;
                strDiagnosis = "Credit";
            }
            else
            {
                strDiagnosis = "Debt";
            }
            item.DifferenceAmount = DifferenceAmount;
            item.Diagnosis = strDiagnosis;
            item.CurrentCurrencyName = CurrentCurrencyName;
        }

        return new ResultDto<List<ResultAllUsersDto>>
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = lstResultAllUsers,
            ListCount = rowsCount
        };
    }
}