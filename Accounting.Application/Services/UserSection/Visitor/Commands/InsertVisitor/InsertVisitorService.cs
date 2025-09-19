using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitor;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Common.Securities;
using Accounting.Domain.Entities.Identity;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitor;

public class InsertVisitorService : IInsertVisitorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertVisitorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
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
    public ResultWithValidationDto<ResultInsertVisitorDto> InsertVisitor(VisitorInsertFrm VisitorInsert, ResultGetTokenDto resultGetToken)
    {
        Guid UserId = Guid.NewGuid();
        clsProvinceCity Country = _context.ProvinceCities.Where(x => x.ID == VisitorInsert.NationalityId).FirstOrDefault();
        if (Country != null)
        {
            ValidateVisitorInsert validateUserInsert = new ValidateVisitorInsert();
            if (VisitorInsert.NationalCode != null)
            {
                List<ValidatorCheck> lstValidatorCheckNC = validateUserInsert.CheckNationalCode(VisitorInsert, _context);
                if (lstValidatorCheckNC.Count != 0)
                {
                    return new ResultWithValidationDto<ResultInsertVisitorDto>
                    {
                        IsSuccess = false,
                        Message = "there is exist one or some errors, ",
                        Data = new ResultInsertVisitorDto(),
                        Errors = lstValidatorCheckNC,
                    };
                }
            }
            string strUserName = "";
            if (VisitorInsert.Mobile != null)
            {
                List<ValidatorCheck> lstValidatorCheck = validateUserInsert.CheckUserName(VisitorInsert, _context);
                if (lstValidatorCheck.Count != 0)
                {
                    return new ResultWithValidationDto<ResultInsertVisitorDto>
                    {
                        IsSuccess = false,
                        Message = "there is exist one or some errors,",
                        Data = new ResultInsertVisitorDto(),
                        Errors = lstValidatorCheck,
                    };
                }
                else
                    strUserName = VisitorInsert.Mobile;
            }
            else
                strUserName = GenerateUserNameForForeign();

            var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToLower() == "GPFNUT".ToLower())
                .Select(QS => new GeneratePasswordTypeForNewVisitorDto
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
                    DefaultPasswordForNewVisitorDto QuestionSettingDefaultPassword = _context.QuestionSettings
                        .Where(x => x.Abbreviation.ToLower() == "DPFNU".ToLower())
                        .Select(QS => new DefaultPasswordForNewVisitorDto
                        {
                            DefaultPasswordForNewVisitor = QS.Settings.FirstOrDefault().AnswerValueText,
                        }).FirstOrDefault();

                    if (QuestionSettingDefaultPassword.DefaultPasswordForNewVisitor != null)
                        strPassWord = QuestionSettingDefaultPassword.DefaultPasswordForNewVisitor;
                    else
                        strPassWord = "12345678";
                }
                else if (QuestionSetting.GeneratePasswordType.ToLower() == "mobilenum")
                {
                    strPassWord = VisitorInsert.Mobile;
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
                FirstName = VisitorInsert.FirstName,
                LastName = VisitorInsert.LastName,
                PhoneNumber = VisitorInsert.Mobile,
                NationalCode = VisitorInsert.NationalCode,
                NationalityId = VisitorInsert.NationalityId,
                Gender = VisitorInsert.Gender,
                LanguageId = VisitorInsert.LanguageId,
                CreatorId = Guid.Parse(resultGetToken.UserId),
                Email = VisitorInsert.Email ?? Guid.NewGuid() + "@racocar.com",
                HasEmail = VisitorInsert.Email != null,
                Status = BalanceStatus.Balanced
            };
            _context.Users.Add(user);
            clsUserIdentity userIdentity = new clsUserIdentity
            {
                UserInfoId = UserId,
                UserName = strUserName,
                Password = HashEncode.HashPassword("12345678")
            };
            _context.UserIdentities.Add(userIdentity);

            clsRole Role = _context.Roles.Where(x => x.Name.ToLower() == "visitor").FirstOrDefault();
            if (Role != null)
            {
                clsUserInRole userInRole = new clsUserInRole
                {
                    RoleId = Role.Id,
                    UserId = UserId,
                };
                _context.UserInRoles.Add(userInRole);
            }
            _context.SaveChanges();

            return new ResultWithValidationDto<ResultInsertVisitorDto>
            {
                IsSuccess = true,
                Message = "insert was done correctly",
                Data = new ResultInsertVisitorDto
                {
                    VisitorId = UserId
                },
                Errors = new List<ValidatorCheck>(),
            };
        }
        else
        {
            return new ResultWithValidationDto<ResultInsertVisitorDto>
            {
                IsSuccess = false,
                Message = "The selected nationaliti is invalid",
                Data = new ResultInsertVisitorDto(),
                Errors = new List<ValidatorCheck>(),
            };
        }
    }
}