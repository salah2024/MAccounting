using Accounting.Application.Interface.Context;
using Accounting.Application.Interface.User.Queries.UpdateUserByAdmin;
using Accounting.Application.Services.User.CheckUserFieldsForRegister;
using Accounting.Application.Services.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.CreditLimitForCustomer;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.User.Commands.UpdateUserByAdmin
{
    public class UpdateUserByAdminService: IUpdateUserByAdminService
    {
        private readonly IDataBaseContext _context;
        private readonly IAppLogService _appLogService;

        public UpdateUserByAdminService(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }
        public ResultDto<ResultUpdateUserByAdminDto> UpdateUserByAdmin(UserUpdateUserByAdminFrm Request)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            try
            {
                RequestCheckUserFieldsForRegisterDto requestCheckNationalCodeDto = new RequestCheckUserFieldsForRegisterDto()
                {
                    NationalCode = Request.NationalCode,
                    PercentOff = Request.PercentOff,    
                    IsCheckUserName = false
                };

                ValidateCheckUserFieldsForRegister validateCheckUserFieldsForRegister = new ValidateCheckUserFieldsForRegister(_context);
                List<ResultCheckUserFieldsForRegisterDto> resultCheckUserFieldsForRegister = validateCheckUserFieldsForRegister.CheckUserFieldsForRegister(requestCheckNationalCodeDto);

                bool Check = true;
                string strErrorMessages = "";
                foreach (var item in resultCheckUserFieldsForRegister)
                {
                    if (item.Status == false)
                    {
                        Check = false;
                        strErrorMessages += item.Message + " - ";
                    }
                }

                if (!Check)
                {
                    string strMessage = strErrorMessages;
                    Guid UserId = new Guid();
                    LoggPropertyDto loggProperty = new LoggPropertyDto
                    {
                        Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                        Message = strMessage,
                        Logger = UserId.ToString(),
                        logLevel = LogLevel.Warning,
                        ApplicationName = "Warning"
                    };
                    loggedSave.LoggedSaveMethod(loggProperty);

                    return new ResultDto<ResultUpdateUserByAdminDto>
                    {
                        IsSuccess = false,
                        Message = strErrorMessages,
                        Data = new ResultUpdateUserByAdminDto(),
                    };
                }
                else
                {
                    Guid UserId = Request.UserId;
                    var CurrentUser = _context.UserInfos.Where(x => x.ID == UserId).FirstOrDefault();
                    if (CurrentUser!=null)
                    {
                        CurrentUser.FirstName = Request.FirstName;
                        CurrentUser.LastName = Request.LastName;
                        CurrentUser.Email = Request.Email;
                        CurrentUser.DisplayName = Request.DisplayName;
                        CurrentUser.BirthDate = Request.BirthDate;
                        CurrentUser.Mobile = Request.Mobile;
                        CurrentUser.NationalCode = Request.NationalCode;
                        CurrentUser.LanguageId = Request.LanguageId;
                        CurrentUser.UpdateDateTime = DateTime.Now;
                    }

                    var CurrentuserPercentOff = _context.UserPercentOffs.Where(x => x.UserInfoId == UserId && x.IsDeleted==false).FirstOrDefault();
                    if (CurrentuserPercentOff.PercentOff != Request.PercentOff)
                    {
                        CurrentuserPercentOff.IsDeleted = true;
                        CurrentuserPercentOff.RemoveDateTime = DateTime.Now;
                        clsUserPercentOff userPercentOff = new clsUserPercentOff
                        {
                            UserInfoId = UserId,
                            PercentOff = Request.PercentOff,
                        };
                        _context.UserPercentOffs.Add(userPercentOff);
                    }
                    
                    //var AllUserRoles = _context.UserInRoles.Where(x => x.UserInfoId == UserId && x.IsDeleted==false).ToList();
                    //foreach (var item in AllUserRoles)
                    //{
                    //    item.IsDeleted = true;
                    //    item.RemoveDateTime = DateTime.Now;
                    //}
                    //foreach (var item in Request.lstRoles)
                    //{
                    //    clsUserInRole userInRole = new clsUserInRole()
                    //    {
                    //        UserInfoId = UserId,
                    //        RoleId = item.RoleId,
                    //        IsActive = true,
                    //    };
                    //    _context.UserInRoles.Add(userInRole);
                    //}

                    //var AllUserGuilds = _context.UserInfoGuildses.Where(x => x.UserInfoId == UserId && x.IsDeleted==false).ToList();
                    //foreach (var item in AllUserGuilds)
                    //{
                    //    item.IsDeleted = true;
                    //    item.RemoveDateTime = DateTime.Now;
                    //}
                    //foreach (var item in Request.lstUserInfoGuilds)
                    //{
                    //    clsUserInfoGuilds userInfoGuilds = new clsUserInfoGuilds()
                    //    {
                    //        UserInfoId = UserId,
                    //        GuildsId = item.GuildsId
                    //    };
                    //    _context.UserInfoGuildses.Add(userInfoGuilds);
                    //}

                    var AllCreditLimitForCustomer = _context.CreditLimitForCustomers
                        .Where(x => x.UserInfoId == UserId && x.IsActive==true).ToList();
                    if (AllCreditLimitForCustomer.Count != 0)
                    {
                        foreach (var item in AllCreditLimitForCustomer)
                        {
                            item.IsActive = false;
                            item.UpdateDateTime = DateTime.Now;
                        }
                    }
                    foreach (var item in Request.lstCreditLimitForCustomer)
                    {
                        clsCreditLimitForCustomer creditLimitForCustomer = new clsCreditLimitForCustomer()
                        {
                            UserInfoId = UserId,
                            Amount = item.Amount,
                            IsCash = item.IsCash,
                            IsActive = true,
                            Date = item.Date,
                        };
                        _context.CreditLimitForCustomers.Add(creditLimitForCustomer);
                    }
                    _context.SaveChanges();

                    string strMessage = "Update was successful";
                    Guid UserloggerId = new Guid();
                    LoggPropertyDto loggProperty = new LoggPropertyDto
                    {
                        Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                        Message = strMessage,
                        Logger = UserloggerId.ToString(),
                        logLevel = LogLevel.Information,
                        ApplicationName = "Information"
                    };
                    loggedSave.LoggedSaveMethod(loggProperty);

                    return new ResultDto<ResultUpdateUserByAdminDto>
                    {
                        IsSuccess = true,
                        Message = strMessage,
                        Data = new ResultUpdateUserByAdminDto
                        {
                            UserId = UserId
                        },
                    };
                }
            }
            catch (Exception ex)
            {
                string strMessage = "An error occurred while updating";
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

                return new ResultDto<ResultUpdateUserByAdminDto>
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultUpdateUserByAdminDto(),
                };
            }
        }
    }
}
