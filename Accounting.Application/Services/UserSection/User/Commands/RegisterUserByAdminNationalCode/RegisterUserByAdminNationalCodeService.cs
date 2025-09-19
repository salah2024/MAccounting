using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterUserByAdminNationalCode;
using Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminNationalCode;
using Accounting.Common.Dto;
using Accounting.Common.Generate.RandomNumber;
using Accounting.Common.LoggedSave;
using Accounting.Common.Securities;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserByAdminNationalCode
{
    public class RegisterUserByAdminNationalCodeService: IRegisterUserByAdminNationalCodeService
    {
        private readonly IDataBaseContext _context;
        private readonly IAppLogService _appLogService;
        public RegisterUserByAdminNationalCodeService(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }

        public ResultDto<ResultRegisterUserByAdminNationalCodeDto> RegisterUserByAdminNationalCode(RegisterUserByAdminNationalCodeFrm request)
        {
            try
            {
                RequestCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto requestCheckNationalCodeDto =
                    new RequestCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto()
                    {
                        NationalCode = request.NationalCode,
                    };
                CheckUserNationalCodeForRegisterUserByAdminNationalCode validateCheckUserNationalCodeForRegisterUserByAdminNationalCode = new CheckUserNationalCodeForRegisterUserByAdminNationalCode(_context);
                List<ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto> resultCheckUserFieldsForRegister =
                    validateCheckUserNationalCodeForRegisterUserByAdminNationalCode.CheckUserFieldsForRegister(requestCheckNationalCodeDto);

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
                    return new ResultDto<ResultRegisterUserByAdminNationalCodeDto>
                    {
                        IsSuccess = false,
                        Message = strErrorMessages,
                        Data = new ResultRegisterUserByAdminNationalCodeDto(),
                    };
                }
                else
                {
                    clsUserInfo user = new clsUserInfo
                    {
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        NationalCode = request.NationalCode,
                        LanguageId = _context.BaseInfos.Include(x => x.BaseInfoType)
                        .FirstOrDefault(x => x.Name.ToLower() == "fa-ir" && x.BaseInfoType.Name.ToLower() == "language").ID,
                    };
                    _context.UserInfos.Add(user);
                    Guid UserId = user.ID;

                    clsUserIdentity userIdentity = new clsUserIdentity
                    {
                        UserName = request.NationalCode,
                        Password = HashEncode.HashPassword(GenerateRandomNumber.NewRandomNumber().ToString()),
                        UserInfoId = UserId
                    };
                    _context.UserIdentities.Add(userIdentity);
                    _context.SaveChanges();

                    string strMessage = "insert was done correctly";
                    return new ResultDto<ResultRegisterUserByAdminNationalCodeDto>
                    {
                        IsSuccess = true,
                        Message = strMessage,
                        Data = new ResultRegisterUserByAdminNationalCodeDto
                        {
                            UserId = UserId
                        },
                    };
                }
            }
            catch (Exception ex)
            {
                LoggedSave loggedSave = new LoggedSave(_appLogService);
                string strMessage = "An error occurred while inserting";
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

                return new ResultDto<ResultRegisterUserByAdminNationalCodeDto>
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultRegisterUserByAdminNationalCodeDto(),
                };
            }
        }
    }
}
