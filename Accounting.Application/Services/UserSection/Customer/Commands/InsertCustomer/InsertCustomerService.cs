using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomer;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.User.Commands.InsertUser;
using Accounting.Common.Generate.Token;
using Accounting.Common.Helpers;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomer;

public class InsertCustomerService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService)
    : IInsertCustomerService
{

    #region DP

    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();

    #endregion
    #region GenerateUserNameForUserForeign

    public string GenerateUserNameForUserForeign()
    {
        bool blnCheckExistUserName = true; // بررسی موجود بودن نام کاربری
        long randomNumberForUseUserName = 0; // ایجاد نام کاربری برای کاربر جدید
        while (blnCheckExistUserName)
        {
            randomNumberForUseUserName = NumberHelpers.GenerateRandomNumberSafely(112131, 969798);
            blnCheckExistUserName = _context.UserIdentities.Any(x => x.UserName == randomNumberForUseUserName.ToString());
        }
        return randomNumberForUseUserName.ToString();
    }

    #endregion
    public ResultWithValidationDto<ResultInsertCustomerDto> InsertCustomer(CustomerInsertFrm customerInsert)
    {
        Guid userId = StringHelpers.GenerateGuid();
        string u = StringHelpers.GenerateGuidWithOutDash();

        clsProvinceCity? country = _context.ProvinceCities.FirstOrDefault(x => x.ID == customerInsert.NationalityId);
        if (country != null)
        {
            ValidateCustomerInsert validateCustomerInsert = new ValidateCustomerInsert();


            if (customerInsert.NationalCode != null)
            {
                List<ValidatorCheck> lstValidatorCheckNC = validateCustomerInsert.CheckNationalCode(customerInsert, _context);

                if (lstValidatorCheckNC.Count != 0)
                {
                    return new ResultWithValidationDto<ResultInsertCustomerDto>
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.ExistSomeError,
                        Data = new ResultInsertCustomerDto(),
                        Errors = lstValidatorCheckNC,
                    };
                }
            }
            string strUserName = "";
            if (customerInsert.Mobile != null)
            {
                List<ValidatorCheck> lstValidatorCheck = validateCustomerInsert.CheckUserName(customerInsert, _context);
                if (lstValidatorCheck.Count != 0)
                {
                    return new ResultWithValidationDto<ResultInsertCustomerDto>
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.ExistSomeError,
                        Data = new ResultInsertCustomerDto(),
                        Errors = lstValidatorCheck,
                    };
                }
                else
                    strUserName = customerInsert.Mobile;
            }
            else
                strUserName = GenerateUserNameForUserForeign();

            GeneratePasswordTypeForNewUserDto? QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToLower() == "GPFNUT".ToLower())
                .Select(QS => new GeneratePasswordTypeForNewUserDto
                {
                    GeneratePasswordType = QS.Settings.FirstOrDefault() != null ? QS.Settings.Single().Answer.Name : "",
                }).FirstOrDefault();

            string strPassWord = "";
            if (QuestionSetting != null)
            {
                if (QuestionSetting.GeneratePasswordType != null)
                {
                    if (QuestionSetting.GeneratePasswordType.ToLower() == "randomandsendsms")
                    {

                    }
                    else if (QuestionSetting.GeneratePasswordType.ToLower() == "definition")
                    {
                        DefaultPasswordForNewUserDto? QuestionSettingDefaultPassword = _context.QuestionSettings
                            .Where(x => x.Abbreviation.ToLower() == "DPFNU".ToLower())
                            .Select(QS => new DefaultPasswordForNewUserDto
                            {
                                DefaultPasswordForNewUser = QS.Settings.FirstOrDefault() != null ? QS.Settings.Single().AnswerValueText : "",
                            }).FirstOrDefault();

                        if (QuestionSettingDefaultPassword.DefaultPasswordForNewUser != null)
                            strPassWord = QuestionSettingDefaultPassword.DefaultPasswordForNewUser;
                        else
                            strPassWord = "12345678";
                    }
                    else if (QuestionSetting.GeneratePasswordType.ToLower() == "mobilenum")
                    {
                        strPassWord = customerInsert.Mobile;
                    }
                    else
                    {
                        strPassWord = "12345678";
                    }
                }
                else
                {
                    strPassWord = "12345678";
                }
            }

            clsUserInfo user = new clsUserInfo
            {
                Id = userId,
                FirstName = customerInsert.FirstName,
                LastName = customerInsert.LastName,
                PhoneNumber = customerInsert.Mobile,
                NationalCode = customerInsert.NationalCode,
                NationalityId = customerInsert.NationalityId,
                Gender = customerInsert.Gender,
                BirthDate = customerInsert.BirthDate,
                LanguageId = customerInsert.LanguageId,
                CreatorId = _userId,
                InsertDateTime = _now,
                Email = customerInsert.Email ?? customerInsert.Mobile + "@kardanico.ir",
                HasEmail = customerInsert.Email != null,
                Status = BalanceStatus.Balanced
            };
            _context.Users.Add(user);
            clsUserIdentity userIdentity = new clsUserIdentity
            {
                UserInfoId = userId,
                UserName = strUserName,
                Password = NumberHelpers.GenerateRandomNumberSafely(112131, 969798).ToString() //HashEncode.HashPassword(strPassWord)
            };
            _context.UserIdentities.Add(userIdentity);
            clsRole? Role = _context.Roles.Where(x => x.Name.ToLower() == "customer").FirstOrDefault();
            if (Role != null)
            {
                clsUserInRole userInRole = new clsUserInRole
                {
                    RoleId = Role.Id,
                    UserId = userId,
                };
                _context.UserInRoles.Add(userInRole);
            }
            _context.SaveChanges();
            return new ResultWithValidationDto<ResultInsertCustomerDto>
            {
                IsSuccess = true,
                Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",
                Data = new ResultInsertCustomerDto
                {
                    CustomerId = userId
                },
                Errors = new List<ValidatorCheck>(),
            };
        }
        else
        {
            return new ResultWithValidationDto<ResultInsertCustomerDto>
            {
                IsSuccess = false,
                Message = "The selected nationaliti is invalid",
                Data = new ResultInsertCustomerDto(),
                Errors = new List<ValidatorCheck>(),
            };
        }
    }
}