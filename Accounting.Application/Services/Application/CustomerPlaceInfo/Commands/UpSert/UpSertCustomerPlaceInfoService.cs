using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Forms;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSert;
using System.Globalization;
using Accounting.Common.Function;
using Accounting.Common.Constants;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSert;

public class UpSertCustomerPlaceInfoService : IUpSertCustomerPlaceInfoService
{
    private readonly IDataBaseContext _context;
    private bool IsExistPlaceInfo;
    private bool IsConfirmPlaceInfo = true;
    private readonly DateTime _now;
    private readonly IHttpContextAccessor _httpContextAccessor;


    public UpSertCustomerPlaceInfoService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _now = dateTimeService.GetDateTimeNow();
    }


    public async Task<ResultDto<ResultUpsertCustomerPlaceInfoDto>> UpSertCustomerPlaceInfoAsync(InsertNewCustomerPlaceInfoFrm request)
    {
        var resultDto = new ResultDto<ResultUpsertCustomerPlaceInfoDto>();
        var currentVisitorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        if (!await _context.Users.Where(x => x.Id == request.CustomerId).AnyAsync(x => x.CreatorId == currentVisitorId))
        {
            return resultDto;
        }
        var res = new ResultUpsertCustomerPlaceInfoDto();
        //try
        //{
        // بررسی میکنیم که آیا کاربر ارسال شده در سیستم موجود است یا خیر؟

        /*if (!await IsExistCustomer(request.CustomerId))
        {
            resultDto.Message = ConstantKeys.UserNotFound; //"user Not Found";
            return resultDto;
        }*/
        // بررسی میکنیم که آیا برای کاربر ارسال شده فروشگاه محل کار ثبت شده است یا خیر؟
        // اگر محل کار ثبت شده باشد وتایید نشده باشد عملیات آگدیت انجام میشود در غیر اینصور ت عملیات درج
        if (await IsExistCustomerPlaceInfo(request.CustomerPlaceInfoId))
        {
            IsExistPlaceInfo = true;
        }
        if (IsExistPlaceInfo)
        {
            // بررسی میکنیم که آیا اطلاعات محل کار توسط مدیر تایید شده است یا خیر ؟ 
            // اگر تایید شده باشد امکان ویرایش نیست و در همین قسمت پاسخ کاربر را ارسال میکنیم ؟ 
            // اگر تایید نشده باشد اجازه ویرایش را میدهیم ؟ 
            var result = await IsConfirmCustomerPlaceInfo(request.CustomerPlaceInfoId);
            if (result)
            {
                resultDto.Message = "confirmation of the information, it is not possible to edit ";
                return resultDto;
            }
            IsConfirmPlaceInfo = false; // اجازه ویرایش را دارد
        }

        if (IsExistPlaceInfo && !IsConfirmPlaceInfo) // اگر این دو مورد ترو باشد ویرایش انجام میشود
        {
            var resUpdate = await UpsertCustomerPlaceInfo("Update", request, res);
            if (resUpdate.IsSuccess)
            {
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.UpdateDoneSuccessfully; //"update was done correctly";
                resultDto.Data = resUpdate;
                return resultDto;
            }
            resultDto.Message = ConstantKeys.UpdateErrorMessageOccurred; //"An error occurred updating";
            return resultDto;
        }
        if (!IsExistPlaceInfo)
        {
            var resInsert = await UpsertCustomerPlaceInfo("Insert", request, res);
            if (resInsert.IsSuccess)
            {
                resultDto.IsSuccess = true;
                resultDto.Message = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
                resultDto.Data = resInsert;
                return resultDto;
            }
            resultDto.Message = ConstantKeys.InsertErrorMessageOccurred; //"An error occurred inserting";
            return resultDto;
        }

        //}
        //catch (Exception e)
        //{
        //    resultDto.Message = $"An error occurred while {(IsExistPlaceInfo ? "updating" : "inserting")}";
        //}

        return resultDto;
    }

    #region PrivateFunction
    private static string? ConvertToPersianDate(DateTime? dateTime)
    {
        if (dateTime == null)
        {
            return null;
        }

        PersianCalendar persianCalendar = new PersianCalendar();
        int persianYear = persianCalendar.GetYear(dateTime.Value);
        int persianMonth = persianCalendar.GetMonth(dateTime.Value);
        int persianDay = persianCalendar.GetDayOfMonth(dateTime.Value);
        int hour = dateTime.Value.Hour;
        int minute = dateTime.Value.Minute;
        int second = dateTime.Value.Second;

        return $"{persianYear}/{persianMonth:00}/{persianDay:00}@{hour:00}:{minute:00}:{second:00}";
    }
    private static List<string> ConvertStringToGuidList(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new List<string>();
        }


        string[] guidsArray = input.Split(',');
        return new List<string>(guidsArray);
    }
    private async Task<bool> IsExistCustomer(Guid customerId)
    {

        return await _context.Users.AnyAsync(u => u.Id == customerId);
    }

    private async Task<bool> IsExistCustomerPlaceInfo(Guid customerPlaceInfoId)
    {

        return await _context.CustomerPlaceInfo.AnyAsync(c => c.ID == customerPlaceInfoId);

    }
    private static string RemoveLeadingZeros(string input)
    {
        return input.TrimStart('0');
    }
    private async Task<ResultUpsertCustomerPlaceInfoDto> UpsertCustomerPlaceInfo(string typeAction, InsertNewCustomerPlaceInfoFrm request, ResultUpsertCustomerPlaceInfoDto result)
    {
        return (typeAction) switch
        {
            "Update" => await UpdateCustomerPlaceInfo(request, result),
            "Insert" => await InsertCustomerPlaceInfo(request, result),
        };
    }

    private async Task<ResultUpsertCustomerPlaceInfoDto> InsertCustomerPlaceInfo(InsertNewCustomerPlaceInfoFrm request, ResultUpsertCustomerPlaceInfoDto result)
    {

        var creatorId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var languageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        clsCustomerPlaceInfo customerPlaceInfo = new clsCustomerPlaceInfo()
        {
            ID = request.CustomerPlaceInfoId,
            UserInfoId = request.CustomerId,
            CreatorId = creatorId,
            RouteId = request.RouteId,
            Name = request.Name,
            Address = request.Address,
            PostalCode = request.PostalCode,
            Lang = request.Lng,
            Lat = request.Lat,
            Phone = request.Phone,
            HasLicense = request.IsHasLicense,
            OwnershipTypeId =  GetOwnerShipId(request.IsOwnerShip),
            WholeSaler = request.IsWholeSeller,
            Metrazh = request.Metrazh,
            InsertDateTime = _now
        };
        _context.CustomerPlaceInfo.Add(customerPlaceInfo);

        #region InsertCustomerPlaceInfoMoreInfoForAppDisabledInPwa




        /*clsCustomerPlaceInfoMoreInfoForApp customerPlaceInfoMoreInfoForApp =
                new clsCustomerPlaceInfoMoreInfoForApp()
                {
                    CustomerPlaceInfoId = customerPlaceInfo.ID,
                    AreaId = request.AreaId,
                    CityId = request.CityId,
                    AreaTitle = request.AreaTitle,
                    ClassTitle = request.ClassTitle,
                    CreatorId = creatorId,
                    GuildTitle = request.GuildTitle,
                    InsertDateTime = _now,
                    IsAnyPhoto = request.isAnyPhoto,
                    IsAnyVideo = request.isAnyVideo,
                    IsLegalCustomer = request.IsLegalCustomer,
                    Keywords = string.Join(",", request.Keywords),
                    LstAllSocialMediaTypeIds = string.Join(",", request.lstAllSocialMediaTypeIds),
                    MaxOrderSize = request.MaxOrderSize,
                    OwnerShipTitle = request.OwnerShipTitle,
                    PersonnelCount = request.personnelCount,
                    RouteTitle = request.RouteTitle,
                    IsDeleted = false

                };
            _context.ClsCustomerPlaceInfoMoreInfoForApps.Add(customerPlaceInfoMoreInfoForApp);*/
        #endregion

        clsCustomerPlaceInfoClass customerPlaceInfoClass = new clsCustomerPlaceInfoClass()
        {

            CustomerPlaceInfoId = request.CustomerPlaceInfoId,
            ClassId = request.ClassId,
            IsActive = true,
            FromDate = _now,
            InsertDateTime = _now,
            CreatorId = creatorId,

        };
        _context.CustomerPlaceInfoClasses.Add(customerPlaceInfoClass);
        clsCustomerPlaceInfoGuild customerPlaceInfoGuild = new clsCustomerPlaceInfoGuild()
        {

            CustomerPlaceInfoId = request.CustomerPlaceInfoId,
            CreatorId = creatorId,
            InsertDateTime = _now,
            GuildId = request.GuildId

        };
        _context.CustomerPlaceInfoGuilds.Add(customerPlaceInfoGuild);
        if (request.IsLegalCustomer)
        {
            clsCompanyInfo companyInfo = new clsCompanyInfo()
            {
                CustomerPlaceInfoId = request.CustomerPlaceInfoId,
                EconomicCode = request.EconomicCode,
                RegisterCode = request.RegisterCode,
                NationalCode = request.NationalCode,
                CreatorId = creatorId,
                InsertDateTime = _now

            };
            customerPlaceInfo.CompanyInfo = companyInfo;
            //_context.CompanyInfos.Add(companyInfo);
        }
        try
        {
            await _context.SaveChangesAsync();
            result.IsSuccess = true;
            _context.Entry(customerPlaceInfo).State = EntityState.Detached;
            customerPlaceInfo = await _context.CustomerPlaceInfo
                .Include(x => x.CustomerPlaceInfoMoreInfoForApp)
                .Include(x => x.CustomerPlaceInfoClasses)
                .Include(x => x.CustomerPlaceInfoGuilds)
                .Include(x => x.CompanyInfo)
                .FirstOrDefaultAsync(c => c.ID == request.CustomerPlaceInfoId && c.UserInfoId == request.CustomerId);
            return ResultUpsert(result, customerPlaceInfo);
        }
        catch (Exception ex)
        {

            result.IsSuccess = false;
            return result;

        }
    }
    private async Task<ResultUpsertCustomerPlaceInfoDto> UpdateCustomerPlaceInfo(InsertNewCustomerPlaceInfoFrm request,
        ResultUpsertCustomerPlaceInfoDto result)
    {

        var getInfoCustomerPlaceInfo = await _context.CustomerPlaceInfo
            .Include(x => x.CustomerPlaceInfoMoreInfoForApp)
            .Include(x => x.CustomerPlaceInfoClasses)
            .Include(x => x.CustomerPlaceInfoGuilds)
            .Include(x => x.CompanyInfo)
            .FirstOrDefaultAsync(c => c.ID == request.CustomerPlaceInfoId && c.UserInfoId == request.CustomerId);
        var hasMoreInfo = getInfoCustomerPlaceInfo?.CustomerPlaceInfoMoreInfoForApp != null;
        var hasCompanyInfo = getInfoCustomerPlaceInfo?.CompanyInfo != null;
        if (getInfoCustomerPlaceInfo != null)
        {
            getInfoCustomerPlaceInfo.RouteId = request.RouteId;
            getInfoCustomerPlaceInfo.Name = request.Name;
            getInfoCustomerPlaceInfo.Lang = request.Lng;
            getInfoCustomerPlaceInfo.Lat = request.Lat;
            getInfoCustomerPlaceInfo.Phone = request.Phone;
            getInfoCustomerPlaceInfo.PostalCode = request.PostalCode;
            getInfoCustomerPlaceInfo.Address = request.Address;
            getInfoCustomerPlaceInfo.Metrazh = request.Metrazh;
            getInfoCustomerPlaceInfo.HasLicense = request.IsHasLicense;
            getInfoCustomerPlaceInfo.OwnershipTypeId = GetOwnerShipId(request.IsOwnerShip);//request.IsOwnerShipId;
            getInfoCustomerPlaceInfo.WholeSaler = request.IsWholeSeller;
            getInfoCustomerPlaceInfo.UpdateDateTime = _now;
            getInfoCustomerPlaceInfo.UpdaterId = request.CreatorId;

            #region InsertMoreInfoAppDisabledInPwa




            /*if (!hasMoreInfo)
                {
                    clsCustomerPlaceInfoMoreInfoForApp customerPlaceInfoMoreInfoForApp =
                        new clsCustomerPlaceInfoMoreInfoForApp()
                        {
                            CustomerPlaceInfoId = getInfoCustomerPlaceInfo.ID,
                            AreaId = request.AreaId,
                            CityId = request.CityId,
                            AreaTitle = request.AreaTitle,
                            ClassTitle = request.ClassTitle,
                            CreatorId = request.CreatorId,
                            GuildTitle = request.GuildTitle,
                            InsertDateTime = _now,
                            IsAnyPhoto = request.isAnyPhoto,
                            IsAnyVideo = request.isAnyVideo,
                            IsLegalCustomer = request.IsLegalCustomer,
                            Keywords = string.Join(",", request.Keywords),
                            LstAllSocialMediaTypeIds = string.Join(",", request.lstAllSocialMediaTypeIds),
                            MaxOrderSize = request.MaxOrderSize,
                            OwnerShipTitle = request.OwnerShipTitle,
                            PersonnelCount = request.personnelCount,
                            RouteTitle = request.RouteTitle,
                        };
                    _context.ClsCustomerPlaceInfoMoreInfoForApps.Add(customerPlaceInfoMoreInfoForApp);
                }
                else
                {
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.CityId = request.CityId;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.AreaId = request.AreaId;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.IsLegalCustomer = request.IsLegalCustomer;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.Keywords = string.Join(",", request.Keywords);
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.IsAnyPhoto = request.isAnyPhoto;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.IsAnyVideo = request.isAnyVideo;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.LstAllSocialMediaTypeIds = string.Join(",", request.lstAllSocialMediaTypeIds);
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.MaxOrderSize = request.MaxOrderSize;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.AreaTitle = request.AreaTitle;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.RouteTitle = request.RouteTitle;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.GuildTitle = request.GuildTitle;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.ClassTitle = request.ClassTitle;
                    getInfoCustomerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.OwnerShipTitle = request.OwnerShipTitle;
                }*/
            #endregion
            #region UpdateClassAndGuildDisabledInPwa

            clsCustomerPlaceInfoClass customerPlaceInfoClass = getInfoCustomerPlaceInfo.CustomerPlaceInfoClasses.FirstOrDefault(x => x.IsActive == true);
            if (customerPlaceInfoClass != null)
            {
                customerPlaceInfoClass.IsActive = false;
                customerPlaceInfoClass.ToDate = _now;
            }
            _context.CustomerPlaceInfoClasses.Add(new clsCustomerPlaceInfoClass()
            {
                ClassId = request.ClassId,
                CustomerPlaceInfoId = getInfoCustomerPlaceInfo.ID,
                CreatorId = request.CreatorId,
                InsertDateTime = _now,
                IsActive = true,
            });

            foreach (var placeInfoGuild in getInfoCustomerPlaceInfo.CustomerPlaceInfoGuilds)
            {
                placeInfoGuild.IsDeleted = true;
                placeInfoGuild.DeleterId = request.CreatorId;
                placeInfoGuild.RemoveDateTime = _now;
            }
            //فیلتر ثبت همزمان چند guildid با شرط اینکه isdelete یکی فقط false باشد اعمال نشده است
            _context.CustomerPlaceInfoGuilds.Add(new clsCustomerPlaceInfoGuild()
            {
                GuildId = request.GuildId,
                CustomerPlaceInfoId = getInfoCustomerPlaceInfo.ID,
                CreatorId = request.CreatorId,
                InsertDateTime = _now,

            });
            #endregion

            if (request.IsLegalCustomer)
            {
                if (!hasCompanyInfo)
                {
                    clsCompanyInfo clsCompanyInfo = new clsCompanyInfo()
                    {
                        CustomerPlaceInfoId = getInfoCustomerPlaceInfo.ID,
                        EconomicCode = request.EconomicCode,
                        RegisterCode = request.RegisterCode,
                        NationalCode = request.NationalCode,
                    };
                    _context.CompanyInfos.Add(clsCompanyInfo);
                }
                getInfoCustomerPlaceInfo.CompanyInfo.EconomicCode = request.EconomicCode;
                getInfoCustomerPlaceInfo.CompanyInfo.RegisterCode = request.RegisterCode;
                getInfoCustomerPlaceInfo.CompanyInfo.NationalCode = request.NationalCode;

            }
            else
            {
                // getInfoCustomerPlaceInfo.CompanyInfo.EconomicCode = String.Empty;
                // getInfoCustomerPlaceInfo.CompanyInfo.RegisterCode = String.Empty;
                //getInfoCustomerPlaceInfo.CompanyInfo.NationalCode = String.Empty;
            }
            try
            {
                await _context.SaveChangesAsync();
                result.IsSuccess = true;
                _context.Entry(getInfoCustomerPlaceInfo).State = EntityState.Detached;
                getInfoCustomerPlaceInfo = await _context.CustomerPlaceInfo
                    .Include(x => x.CustomerPlaceInfoMoreInfoForApp)
                    .Include(x => x.CustomerPlaceInfoClasses)
                    .Include(x => x.CustomerPlaceInfoGuilds)
                    .Include(x => x.CompanyInfo)
                    .FirstOrDefaultAsync(c => c.ID == request.CustomerPlaceInfoId && c.UserInfoId == request.CustomerId);
                return ResultUpsert(result, getInfoCustomerPlaceInfo);
            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                return result;
            }
        }
        else
        {
            result.IsSuccess = false;
            return result;
        }
    }

    private Task<bool> IsConfirmCustomerPlaceInfo(Guid customerPlaceInfoId)
    {
        return _context.CustomerPlaceInfo.Where(u => u.ID == customerPlaceInfoId)
            .Select(x => x.Confirm)
            .FirstOrDefaultAsync();
    }

    private ResultUpsertCustomerPlaceInfoDto ResultUpsert(ResultUpsertCustomerPlaceInfoDto result, clsCustomerPlaceInfo customerPlaceInfo)
    {
        //result.CustomerId = customerPlaceInfo.UserInfoId;
        result.RouteId = customerPlaceInfo.RouteId;
        result.CreatorId = customerPlaceInfo.CreatorId;
        result.Name = customerPlaceInfo.Name;
        result.Address = customerPlaceInfo.Address;
        result.PostalCode = customerPlaceInfo.PostalCode;
        result.Lng = customerPlaceInfo.Lang;
        result.Lat = customerPlaceInfo.Lat;
        result.Phone = RemoveLeadingZeros(customerPlaceInfo.Phone);
        result.IsHasLicense = customerPlaceInfo.HasLicense;
        result.IsOwnerShipId = customerPlaceInfo.OwnershipTypeId;
        result.IsHoleSeller  = customerPlaceInfo.WholeSaler;
        result.Metrazh = customerPlaceInfo.Metrazh;
        result.CustomerPlaceInfoId = customerPlaceInfo.ID;
        result.UpdateTime = ConvertToPersianDate(customerPlaceInfo.UpdateDateTime);
        result.IsConfirmed = customerPlaceInfo.Confirm;
        //result.ConfirmedTime = ConvertToPersianDate(customerPlaceInfo.ConfirmTime);
        result.InsertDate = ConvertToPersianDate(customerPlaceInfo.InsertDateTime);
        //result.AreaId = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.AreaId;
        //result.CityId = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.CityId;

        /*result.AreaTitle = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.AreaTitle;
        result.ClassTitle = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.ClassTitle;
        result.GuildTitle = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.GuildTitle;
        result.IsAnyPhoto = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.IsAnyPhoto;
        result.IsAnyVideo = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.IsAnyVideo;
        result.IsLegalCustomer = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.IsLegalCustomer;
        result.Keywords = FunctionPublic.StringToArray(customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.Keywords);
        result.lstAllSocialMediaTypeIds = FunctionPublic.StringToArray(customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.LstAllSocialMediaTypeIds);
        result.MaxOrderSize = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.MaxOrderSize;
        result.OwnerShipTitle = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.OwnerShipTitle;
        result.personnelCount = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.PersonnelCount;
        result.RouteTitle = customerPlaceInfo.CustomerPlaceInfoMoreInfoForApp.RouteTitle;
        result.RegisterCode = customerPlaceInfo.CompanyInfo.RegisterCode;
        result.NationalCode = customerPlaceInfo.CompanyInfo.NationalCode;
        result.EconomicCode = customerPlaceInfo.CompanyInfo.EconomicCode;*/

        result.GuildId = customerPlaceInfo.CustomerPlaceInfoGuilds.Where(x => !x.IsDeleted).Select(c => (Guid?)c.GuildId).FirstOrDefault();
        result.ClassId = customerPlaceInfo.CustomerPlaceInfoClasses.Where(x => x is { IsActive: true, IsDeleted: false }).Select(c => (Guid?)c.ClassId).FirstOrDefault();

        return result;
    }

    private Guid GetOwnerShipId(bool isOwnerShip)
    {

        var baseInfo = _context.BaseInfos
            .Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "ownershiptype")
            .ToList();
        if (isOwnerShip)
        {
            return baseInfo.Where(c => c.Name == "Owner").Select(c => c.ID).FirstOrDefault();
        }
        return baseInfo.Where(c => c.Name == "Rental").Select(c => c.ID).FirstOrDefault();
    }

    #endregion

}