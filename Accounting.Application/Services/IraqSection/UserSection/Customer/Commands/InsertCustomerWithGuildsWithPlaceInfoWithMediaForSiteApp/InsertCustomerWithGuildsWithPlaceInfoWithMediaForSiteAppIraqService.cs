using System.Reflection;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;
using Accounting.Application.Services.UserSection.User.Commands.InsertUser;
using Accounting.Common;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Securities;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraq;



public class InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService: IInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    private void uploadFiles(IFormFile Item, string DirectoryName, string FileName)
    {
        string FilePath = Path.Combine(DirectoryName);
        if (!Directory.Exists(FilePath))
            Directory.CreateDirectory(FilePath);
        var fileName = FileName;
        var filePath = Path.Combine(FilePath, fileName);
        using (FileStream fs = File.Create(filePath))
        {
            Item.CopyTo(fs);
        }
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
    public ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto> InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraq(
        InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqFrm customerInsert)
    {
        try
        {
            Guid UserId = Guid.NewGuid();
            clsProvinceCity Country = _context.ProvinceCities.Where(x => x.ID == customerInsert.NationalityId).FirstOrDefault();
            if (Country != null)
            {
                ValidateCustomerInsertForSiteAppIraq validateCustomerInsert = new ValidateCustomerInsertForSiteAppIraq();
                if (customerInsert.NationalCode != null)
                {
                    List<ValidatorCheck> lstValidatorCheckNC = validateCustomerInsert.CheckNationalCode(customerInsert, _context);
                    if (lstValidatorCheckNC.Count != 0)
                    {
                        return new ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto>
                        {
                            IsSuccess = false,
                            Message = "there is exist one or some errors, ",
                            Data = new ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto(),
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
                        return new ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto>
                        {
                            IsSuccess = false,
                            Message = "there is exist one or some errors,",
                            Data = new ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto(),
                            Errors = lstValidatorCheck,
                        };
                    }
                    else
                        strUserName = customerInsert.Mobile;
                }
                else
                    strUserName = GenerateUserNameForForeign();

                var QuestionSetting = _context.QuestionSettings
                    .Where(x => x.Abbreviation.ToLower() == "GPFNUT".ToLower())
                    .Select(QS => new GeneratePasswordTypeForNewUserDto
                    {
                        GeneratePasswordType = QS.Settings.FirstOrDefault().Answer.Name,
                    }).FirstOrDefault();
                string strPassWord = "";
                if (QuestionSetting != null)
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
                        {
                            strPassWord = QuestionSettingDefaultPassword.DefaultPasswordForNewUser;
                        }
                        else
                        {
                            strPassWord = "12345678";
                        }
                               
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
                clsUserInfo user = new clsUserInfo
                {
                    Id = UserId,
                    FirstName = customerInsert.FirstName,
                    LastName = customerInsert.LastName,
                    PhoneNumber = customerInsert.Mobile,
                    Email = customerInsert.Email,
                    NationalCode = customerInsert.NationalCode,
                    NationalityId = customerInsert.NationalityId,
                    Gender = customerInsert.Gender,
                    LanguageId = customerInsert.LanguageId,
                    CreatorId = customerInsert.CreatorId,
                    Address = ""
                };
                _context.Users.Add(user);
                clsUserIdentity userIdentity = new clsUserIdentity
                {
                    UserInfoId = UserId,
                    UserName = strUserName,
                    Password = HashEncode.HashPassword(strPassWord)
                };
                _context.UserIdentities.Add(userIdentity);
                //if (customerInsert.lstSocial.Count > 0)
                //{
                //    foreach (var item in customerInsert.lstSocial)
                //    {
                //        clsUserInfoSocialNumber userInfoSocialNumber = new clsUserInfoSocialNumber()
                //        {
                //            UserInfoId = UserId,
                //            TypeId = item.SocialId,
                //            Number = item.SocialNumber
                //        };
                //        _context.UserInfoSocialNumbers.Add(userInfoSocialNumber);
                //    }
                //}

                clsRole Role = _context.Roles.Where(x => x.Name.ToLower() == "customer").FirstOrDefault();
                if (Role != null)
                {
                    clsUserInRole userInRole = new clsUserInRole
                    {
                        RoleId = Role.Id,
                        UserId = UserId,
                    };
                    _context.UserInRoles.Add(userInRole);
                }

                if (customerInsert.GuildId.Count > 0)
                {
                    foreach (var item in customerInsert.GuildId)
                    {
                        clsUserInfoGuilds userInGuild = new clsUserInfoGuilds()
                        {
                            UserInfoId = UserId,
                            GuildsId = item
                        };
                        _context.UserInfoGuildses.Add(userInGuild);
                    }
                }
                Guid customerPlaceId = Guid.NewGuid();
                clsCustomerPlaceInfo CustomerPlaceInfo = new clsCustomerPlaceInfo()
                {
                    ID = customerPlaceId,
                    Name = customerInsert.PlaceInfo.Name,
                    Lang = customerInsert.PlaceInfo.Lang,
                    Lat = customerInsert.PlaceInfo.Lat,
                    Phone = customerInsert.PlaceInfo.Phone,
                    PostalCode = customerInsert.PlaceInfo.PostalCode,
                    Address = customerInsert.PlaceInfo.Address,
                    RouteId = customerInsert.PlaceInfo.RouteId,
                    UserInfoId = UserId,
                };
                _context.CustomerPlaceInfo.Add(CustomerPlaceInfo);
                if (customerInsert.IsLegal)
                {
                    clsCompanyInfo companyInfo = new clsCompanyInfo()
                    {
                        CustomerPlaceInfoId = CustomerPlaceInfo.ID,
                        EconomicCode = customerInsert.PlaceInfo.CompanyInfoInPlaceinfoList.EconomicCode,
                        RegisterCode = customerInsert.PlaceInfo.CompanyInfoInPlaceinfoList.RegisterCode,
                        NationalCode = customerInsert.PlaceInfo.CompanyInfoInPlaceinfoList.NationalCode,
                    };
                    _context.CompanyInfos.Add(companyInfo);
                }

                int intFileNum = 0;
                List<int> intFiles = new List<int>();

                List<clsCustomerPlaceMedia> lstCustomerPlaceMedia = _context.CustomerPlaceMedias
                    .Where(x => x.CustomerPlaceId == customerPlaceId).OrderBy(x => x.Order).ToList();
                if (lstCustomerPlaceMedia != null)
                {
                    intFileNum = lstCustomerPlaceMedia.Count + 1;
                }
                string DirectoryName = "Medias/CustomerPlace";
                int Order = lstCustomerPlaceMedia.Count != 0 ? lstCustomerPlaceMedia.LastOrDefault().Order + 1 : 1;
                for (int i = 0; i < customerInsert.File.Count; i++)
                {
                    uploadFiles(customerInsert.File[i], DirectoryName, intFileNum.ToString() + "_" + customerInsert.File[i].FileName);
                    clsCustomerPlaceMedia customerPlaceMedia = new clsCustomerPlaceMedia()
                    {
                        Media = new clsMedia()
                        {
                            FilePath = DirectoryName,
                            FileName = intFileNum.ToString() + "_" + customerInsert.File[i].FileName,
                            ContentType = customerInsert.File[i].ContentType,
                            FileLength = customerInsert.File[i].Length.ToString(),
                            MediaTypeId = customerInsert.MediaTypeId,
                            Description = "test"//customerInsert.Description,
                        },
                        CustomerPlaceId = customerPlaceId,
                        Order = Order++
                    };
                    _context.CustomerPlaceMedias.Add(customerPlaceMedia);
                    intFiles.Add(intFileNum);
                    intFileNum++;
                }
                    
                //----
                _context.SaveChanges();

                return new ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto>
                {
                    IsSuccess = true,
                    Message = "insert was done correctly",
                    Data = new ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto
                    {
                        CustomerId = UserId
                    },
                    Errors = new List<ValidatorCheck>(),
                };
            }
            else
            {
                return new ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto>
                {
                    IsSuccess = false,
                    Message = "The selected nationaliti is invalid",
                    Data = new ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto(),
                    Errors = new List<ValidatorCheck>(),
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
                Message = ex.Message ,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultWithValidationDto<ResultInsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteAppIraqDto>
            {
                IsSuccess = false,
                Message = ex.Message + strMessage
            };
        }
    }
}