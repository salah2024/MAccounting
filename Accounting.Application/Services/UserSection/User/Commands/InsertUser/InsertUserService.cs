using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Application.Interface.UserSection.User.Commands.InsertUser;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Generate.Token;
using Accounting.Common.Securities;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.UserSection.User.Commands.InsertUser;

public class InsertUserService: IInsertUserService
{
    private readonly IDataBaseContext _context;
    public InsertUserService(IDataBaseContext context)
    {
        _context = context;
    }

    public string GenerateUserNameForForeign()
    {
        Random rnd = new Random();
        bool blnchek = true;
        long lngrRnd = 0;
        while (blnchek)
        {
            lngrRnd = rnd.Next(112131, 989796);
            blnchek = _context.UserIdentities.Any(x => x.UserName == lngrRnd.ToString());
        }
        return lngrRnd.ToString();
    }
    public ResultWithValidationDto<ResultInsertUserDto> InsertUser(UserInsertFrm UserInsert,ResultGetTokenDto resultGetToken)
    {
        Guid UserId = Guid.NewGuid();
        clsProvinceCity Country = _context.ProvinceCities.Where(x => x.ID == UserInsert.NationalityId).FirstOrDefault();
        if (Country != null)
        {
            //if (Country.Name.ToLower() == "iran")
            //{
            ValidateUserInsert validateUserInsert = new ValidateUserInsert();
            if (UserInsert.NationalCode != null)
            {
                List<ValidatorCheck> lstValidatorCheckNC = validateUserInsert.CheckNationalCode(UserInsert, _context);
                if (lstValidatorCheckNC.Count != 0)
                {
                    return new ResultWithValidationDto<ResultInsertUserDto>
                    {
                        IsSuccess = false,
                        Message = "there is exist one or some errors, ",
                        Data = new ResultInsertUserDto(),
                        Errors = lstValidatorCheckNC,
                    };
                }
            }
            string strUserName = "";
            if (UserInsert.Mobile != null)
            {
                List<ValidatorCheck> lstValidatorCheck = validateUserInsert.CheckUserName(UserInsert, _context);
                if (lstValidatorCheck.Count != 0)
                {
                    return new ResultWithValidationDto<ResultInsertUserDto>
                    {
                        IsSuccess = false,
                        Message = "there is exist one or some errors,",
                        Data = new ResultInsertUserDto(),
                        Errors = lstValidatorCheck,
                    };
                }
                else
                    strUserName = UserInsert.Mobile;
            }
            else
                strUserName = GenerateUserNameForForeign();

            //if (UserInsert.lstOtherCallNumbers!=null)
            //{
            //    foreach (var item in UserInsert.lstOtherCallNumbers)
            //    {
            //        clsUserInfoOtherCallNumbers userInfoOtherCallNumbers = new clsUserInfoOtherCallNumbers
            //        {
            //            Name = item.Name,
            //            Number = item.Number,
            //        };
            //        _context.UserInfoOtherCallNumberses.Add(userInfoOtherCallNumbers);
            //    }
            //}
            //if (UserInsert.lstSocialNumbers!=null)
            //{
            //    foreach (var item in UserInsert.lstSocialNumbers)
            //    {
            //        clsUserInfoSocialNumber userInfoSocialNumber = new clsUserInfoSocialNumber
            //        {
            //            TypeId = item.TypeId,
            //            Number = item.Number,
            //        };
            //        _context.UserInfoSocialNumbers.Add(userInfoSocialNumber);
            //    }
            //}
            var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToLower() == "GPFNUT".ToLower())
                .Select(QS => new GeneratePasswordTypeForNewUserDto
                {
                    GeneratePasswordType = QS.Settings.FirstOrDefault().Answer.Name,
                }).FirstOrDefault();
            string strPassWord = "";
            if (QuestionSetting.GeneratePasswordType != null)
            {
                if (QuestionSetting.GeneratePasswordType.ToLower() == "randomandsendsms")
                {

                }
                else if (QuestionSetting.GeneratePasswordType.ToLower() == "definition")
                {
                    DefaultPasswordForNewUserDto QuestionSettingDefaultPassword = _context.QuestionSettings
                        .Where(x => x.Abbreviation.ToLower() == "DPFNU".ToLower())
                        .Select(QS => new DefaultPasswordForNewUserDto
                        {
                            DefaultPasswordForNewUser = QS.Settings.FirstOrDefault().AnswerValueText,
                        }).FirstOrDefault();

                    if (QuestionSettingDefaultPassword.DefaultPasswordForNewUser != null)
                        strPassWord = QuestionSettingDefaultPassword.DefaultPasswordForNewUser;
                    else
                        strPassWord = "12345678";
                }
                else if (QuestionSetting.GeneratePasswordType.ToLower() == "mobilenum")
                {
                    strPassWord = UserInsert.Mobile;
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

            clsUserInfo user = new clsUserInfo
            {
                Id = UserId,
                FirstName = UserInsert.FirstName,
                LastName = UserInsert.LastName,
                PhoneNumber = UserInsert.Mobile,
                NationalCode = UserInsert.NationalCode,
                NationalityId = UserInsert.NationalityId,
                Gender = UserInsert.Gender,
                LanguageId = UserInsert.LanguageId,
                CreatorId = Guid.Parse(resultGetToken.UserId),
                Email = UserInsert.Email ?? Guid.NewGuid()+"@racocar.com",
                HasEmail = UserInsert.Email != null,
                Status = BalanceStatus.Balanced
            };
            _context.Users.Add(user);
            clsUserIdentity userIdentity = new clsUserIdentity
            {
                UserInfoId = UserId,
                UserName = strUserName,
                Password = HashEncode.HashPassword(strPassWord)
            };
            _context.UserIdentities.Add(userIdentity);
            _context.SaveChanges();

            //}
            //else
            //{
            //    List<ValidatorCheck> lstValidatorCheck = validateUserInsert.CheckUserName(UserInsert, _context);
            //    if (lstValidatorCheck.Count != 0)
            //    {
            //        return new ResultWithValidationDto<ResultInsertUserDto>
            //        {
            //            IsSuccess = false,
            //            Message = "there is exist one or some errors,",
            //            Data = new ResultInsertUserDto(),
            //            Errors = lstValidatorCheck,
            //        };
            //    }
            //    else
            //    {
            //        string strUserName = GenerateUserNameForForeign();
            //        if (QuestionSetting != null)
            //        {
            //            if (QuestionSetting.GeneratePasswordType.ToLower() == "randomandsendsms")
            //            {
            //                strPassWord = UserInsert.Mobile;
            //            }
            //            else if (QuestionSetting.GeneratePasswordType.ToLower() == "definition")
            //            {
            //                DefaultPasswordForNewUserDto QuestionSettingDefaultPassword = _context.QuestionSettings
            //                .Where(x => x.Abbreviation.ToLower() == "DPFNU".ToLower())
            //                .Select(QS => new DefaultPasswordForNewUserDto
            //                {
            //                    DefaultPasswordForNewUser = QS.Settings.FirstOrDefault().AnswerValueText,
            //                }).FirstOrDefault();
            //                if (QuestionSettingDefaultPassword != null)
            //                    strPassWord = QuestionSettingDefaultPassword.DefaultPasswordForNewUser;
            //                else
            //                    strPassWord = "12345678";
            //            }
            //            else if (QuestionSetting.GeneratePasswordType.ToLower() == "mobilenum")
            //            {
            //                strPassWord = UserInsert.Mobile;
            //            }
            //            else
            //                strPassWord = "12345678";
            //        }
            //        else
            //        {
            //            strPassWord = "12345678";
            //        }
            //        clsUserInfo user = new clsUserInfo
            //        {
            //            ID=UserId,
            //            FirstName = UserInsert.FirstName,
            //            LastName = UserInsert.LastName,
            //            Mobile = UserInsert.Mobile,
            //            NationalCode = UserInsert.NationalCode,
            //            NationalityId = UserInsert.NationalityId,
            //            Gender = UserInsert.Gender,
            //            LanguageId = UserInsert.LanguageId,
            //            Address = ""
            //        };
            //        _context.UserInfos.Add(user);
            //        clsUserIdentity userIdentity = new clsUserIdentity
            //        {
            //            UserInfoId = UserId,
            //            UserName = strUserName,
            //            Password = HashEncode.HashPassword(strPassWord)
            //        };
            //        _context.UserIdentities.Add(userIdentity);
            //        _context.SaveChanges();
            //        UserId = user.ID;
            //    }
            //}

            return new ResultWithValidationDto<ResultInsertUserDto>
            {
                IsSuccess = true,
                Message = "insert was done correctly",
                Data = new ResultInsertUserDto
                {
                    UserId = UserId
                },
                Errors = new List<ValidatorCheck>(),
            };
        }
        else
        {
            return new ResultWithValidationDto<ResultInsertUserDto>
            {
                IsSuccess = false,
                Message = "The selected nationaliti is invalid",
                Data = new ResultInsertUserDto(),
                Errors = new List<ValidatorCheck>(),
            };
        }
    }
}