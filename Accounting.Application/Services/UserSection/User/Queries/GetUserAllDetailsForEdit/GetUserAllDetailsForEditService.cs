using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserAllDetailsForEdit;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetailsForEdit
{
    public class GetUserAllDetailsForEditService: IGetUserAllDetailsForEditService
    {
        private readonly IDataBaseContext _context;
        private readonly IAppLogService _appLogService;
        public GetUserAllDetailsForEditService(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }

        public ResultDto<ResultUserAllDetailsForEditDto> GetUserAllDetailsForEdit(RequestGetUserAllDetailsForEditDto Request)
        {
            try
            {
                var qryResultAllUsers = _context.UserInfos.Include(p => p.UserIdentity)
                .Include(p => p.userInRoles).Where(x => x.ID == Request.UserId)
                .Select(p => new ResultUserAllDetailsForEditDto()
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    BirthDate = p.BirthDate,
                    Email = p.Email,
                    Mobile = p.Mobile,
                    DisplayName = p.DisplayName,
                    UserName = p.UserIdentity.UserName,
                    IsActive = p.IsActive,
                    NationalCode = p.NationalCode,
                    Gender=p.Gender,
                 
                  //UserGroupId=p.UserGroupId,
                  //  PercentOff=_context.UserPercentOffs.Where(x=>x.UserInfoId==Request.UserId && x.IsDeleted == false).FirstOrDefault().PercentOff,
                  //  lstUserRoles = _context.UserInRoles.Include(x => x.Role)
                  //.Where(x => x.UserInfoId == p.ID && x.IsDeleted == false)
                  //.Select(x => new AllUserRolesForEditDto
                  //{
                  //    RoleId=x.Role.ID,
                  //    RoleName = x.Role.Name,
                  //    Description=x.Role.Description
                  //}).ToList(),

                  //  lstGuilds = _context.UserInfoGuildses.Include(x => x.Guilds)
                  //.Where(x => x.UserInfoId == p.ID && x.IsDeleted == false)
                  //.Select(x => new AllUserGuildsForEditDto
                  //{
                  //    GuildId=x.Guilds.ID,
                  //    GuildName = x.Guilds.Name,
                  //    Description=x.Guilds.Description
                  //}).ToList(),
                  //  lstCreditLimits = _context.CreditLimitForCustomers
                  //.Where(x => x.UserInfoId == p.ID && x.IsActive == true && x.IsDeleted == false)
                  //.Select(x => new CreditLimitForCustomerActiveForEditDto
                  //{
                  //    Amount = x.Amount,
                  //    //Date = x.Date,
                  //    IsCash = x.IsCash,
                  //}).ToList(),
                  //  lstCustomerPlaceInfos = _context.CustomerPlaceInfos.Include(x => x.CompanyInfo)
                  //.Where(x => x.UserInfoId == p.ID && x.IsDeleted == false)
                  //.Select(x => new AllCustomerPlaceInfoForEditDto
                  //{
                  //    Name = x.Name,
                  //    Lang = x.Lang,
                  //    Lat = x.Lat,
                  //    Phone = x.Phone,
                  //    PostalCode = x.PostalCode,
                  //    RouteId = x.Route.ID,
                  //    AreaId = x.Route.Area.ID,
                  //    CityId = x.Route.Area.ProvinceCity.ID,
                  //    ProvinceId = _context.ProvinceCitys.Where(z => z.ID == x.Route.Area.ProvinceCity.ParentId).FirstOrDefault().ID,
                  //    CountryId = _context.ProvinceCitys.Where(k => k.ID == (_context.ProvinceCitys.Where(z => z.ID == x.Route.Area.ProvinceCity.ParentId)
                  //    .FirstOrDefault().ParentId)).FirstOrDefault().ID,
                  //    Address = x.Address,
                  //    CompanyInfo = new CustomerPlaceInfoCompanyInfoForEditDto
                  //    {
                  //        EconomicCode = x.CompanyInfo.EconomicCode,
                  //        NationalCode = x.CompanyInfo.NationalCode,
                  //        RegisterCode = x.CompanyInfo.RegisterCode
                  //    },
                  //}).ToList(),
                }).AsQueryable();
                ResultUserAllDetailsForEditDto ResultUserAllDetails = qryResultAllUsers.FirstOrDefault();
                return new ResultDto<ResultUserAllDetailsForEditDto>
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = ResultUserAllDetails,
                };
            }
            catch (Exception ex)
            {
                string strMessage = "An error occurred while getting details";
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = ex.Message,
                    Logger = strMessage
                };
                LoggedSave loggedSave = new LoggedSave(_appLogService);
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto<ResultUserAllDetailsForEditDto>
                {
                    IsSuccess = false,
                    Message = "Error",
                    Data = new ResultUserAllDetailsForEditDto(),
                };
            }
        }

    }
}
