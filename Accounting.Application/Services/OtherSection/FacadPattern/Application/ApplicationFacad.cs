using Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppVersion;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Application;
using Accounting.Application.Services.Application.Setting.Queries.GetCurrentAppVersion;
using Accounting.Application.Interface.Application.Setting.Commands.GetStatusServer;
using Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppAccessible;
using Accounting.Application.Interface.Application.Users.Commands.LoginUser;
using Accounting.Application.Interface.Application.Users.Queries.GetAllAreaAndRouteWithCityId;
using Accounting.Application.Interface.Application.Users.Queries.GetAllProvinceCityWithVisitorId;
using Accounting.Application.Interface.Application.Users.Queries.GetCurrentStatusLoginVisitor;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Services.Application.Setting.Commands.GetStatusServer;
using Accounting.Application.Services.Application.Setting.Queries.GetCurrentAppAccessible;
using Accounting.Application.Services.Application.Users.Commands.LoginUser;
using Accounting.Application.Services.Application.Users.Queries.GetAllAreaAndRouteWithCityId;
using Accounting.Application.Services.Application.Users.Queries.GetAllProvinceCityWithVisitorId;
using Accounting.Application.Services.Application.Users.Queries.GetCurrentStatusLoginVisitor;
using Accounting.Application.Interface.Application.Customer.Commands.UpSert;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using Accounting.Application.Interface.Application.Customer.Queries.GetCustomerWithMobileNumber;
using Accounting.Application.Services.Application.Customer.Commands.UpSert;
using Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using Accounting.Application.Services.Application.Customer.Queries.GetCustomerWithMobileNumber;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSert;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSert;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;
using Accounting.Application.Interface.Application.Users.Queries.GetAllSocialNumberWithUserId;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomerWithCustomerId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
using Accounting.Application.Services.Application.Users.Queries.GetAllSocialNumberWithUserId;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomerWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;

using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerPlaceId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetPlaceNameWithCustomerPlaceId;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Commands.Upsert;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithIds;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Commands.Upsert;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using UpSertSocialNumberService = Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber.UpSertSocialNumberService;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithIds;
using Accounting.Application.Interface.Application.Statistics.GetStatisticsByVisitorAndCity;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerPlaceId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetPlaceNameWithCustomerPlaceId;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;
using Accounting.Application.Services.Application.Statistics.GetStatisticsByVisitorAndCity;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.Application.Users.Queries.GetAllVisitorRegistrationStatistics;
using Accounting.Application.Services.Application.Users.Queries.GetAllVisitorRegistrationStatistics;
using Accounting.Application.Interface.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;
using Accounting.Application.Services.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.CreateCustomerPlaceInfoForIraq;
using Accounting.Application.Interface.Application.Customer.Commands.UpsertRaco;
using Accounting.Application.Services.Application.Customer.Commands.UpsertRaco;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Application;

public class ApplicationFacad(
    IDataBaseContext context,
    IDateTimeService dateTimeService,
    IHttpContextAccessor httpContextAccessor,
    IApplicationUserManager userManager,
    IMapper mapper)
    : IApplicationFacad
{
    private IGetCurrentAppVersionService _getCurrentAppVersionService;
    public IGetCurrentAppVersionService getCurrentAppVersionService
    {
        get
        {
            return _getCurrentAppVersionService = _getCurrentAppVersionService ?? new GetCurrentAppVersionService(context);
        }
    }

    private IGetCurrentAppAccessibleService _getCurrentAppAccessibleService;

    public IGetCurrentAppAccessibleService getCurrentAppAccessibleService
    {
        get
        {
            return _getCurrentAppAccessibleService =
                _getCurrentAppAccessibleService ?? new GetCurrentAppAccessibleService(context);
        }

    }

    private ILoginUserInAppService _loginUserInAppService;
    public ILoginUserInAppService loginUserInAppService
    {
        get
        {
            return _loginUserInAppService = _loginUserInAppService ?? new LoginUserInAppService(context, dateTimeService);
        }

    }

    private IGetStatusServerService _getStatusServerService;

    public IGetStatusServerService getStatusServerService
    {
        get
        {
            return _getStatusServerService = _getStatusServerService ?? new GetStatusServerService(context);
        }
    }

    private IGetAllCustomerWithCustomerIdService _getAllCustomerWithCustomerIdService;

    public IGetAllCustomerWithCustomerIdService getAllCustomerWithCustomerIdService
    {
        get
        {
            return _getAllCustomerWithCustomerIdService = _getAllCustomerWithCustomerIdService ??
                                                          new GetAllCustomerWithCustomerIdService(context);
        }
    }

    private IUpsertCustomerService _upsertCustomerService;

    public IUpsertCustomerService UpsertCustomerService
    {
        get
        {
            return _upsertCustomerService = _upsertCustomerService ?? new UpsertCustomerService(context, httpContextAccessor, dateTimeService, userManager);
        }
    }

    private IGetCurrentStatusLoginVisitorService _getCurrentStatusLoginVisitorService;
    public IGetCurrentStatusLoginVisitorService getCurrentStatusLoginVisitorService
    {
        get
        {
            return _getCurrentStatusLoginVisitorService = _getCurrentStatusLoginVisitorService ??
                                                          new GetCurrentStatusLoginVisitorService(context);
        }
    }

    private IGetAllProvinceCityWithVisitorIdService _getAllProvinceCityWithVisitorIdService;

    public IGetAllProvinceCityWithVisitorIdService getAllProvinceCityWithVisitorIdService
    {
        get
        {
            return _getAllProvinceCityWithVisitorIdService = _getAllProvinceCityWithVisitorIdService ??
                                                             new GetAllProvinceCityWithVisitorIdService(context);
        }
    }

    private IGetAllAreaAndRouteWithCityIdService _getAllAreaAndRouteWithCityIdService;

    public IGetAllAreaAndRouteWithCityIdService getAllAreaAndRouteWithCityIdService
    {
        get
        {
            return _getAllAreaAndRouteWithCityIdService = _getAllAreaAndRouteWithCityIdService ??
                                                          new GetAllAreaAndRouteWithCityIdService(context);

        }
    }

    private IGetAllRegisterCustomerWithVisitorIdAndCityIdService
        _getAllRegisterCustomerWithVisitorIdAndCityIdService;
    public IGetAllRegisterCustomerWithVisitorIdAndCityIdService getAllRegisterCustomerWithVisitorIdAndCityIdService
    {
        get
        {
            return _getAllRegisterCustomerWithVisitorIdAndCityIdService =
                _getAllRegisterCustomerWithVisitorIdAndCityIdService ??
                new GetAllRegisterCustomerWithVisitorIdAndCityIdService(context);
        }
    }

    private IGetCustomerWithMobileNumberService _getCustomerWithMobileNumberService;
    public IGetCustomerWithMobileNumberService getCustomerWithMobileNumberService
    {
        get
        {
            return _getCustomerWithMobileNumberService = _getCustomerWithMobileNumberService ??
                                                         new GetCustomerWithMobileNumberService(context);
        }
    }

    private IGetAllLocationsPlaceOfCustomerService _getAllLocationsPlaceOfCustomerService;
    public IGetAllLocationsPlaceOfCustomerService getAllLocationsPlaceOfCustomerService
    {
        get
        {
            return _getAllLocationsPlaceOfCustomerService = _getAllLocationsPlaceOfCustomerService ??
                                                            new GetAllLocationsPlaceOfCustomerService(context);
        }
    }

    private IUpSertCustomerPlaceInfoService _upSertCustomerPlaceInfoService;
    public IUpSertCustomerPlaceInfoService upSertCustomerPlaceInfoService
    {
        get
        {
            return _upSertCustomerPlaceInfoService =
                _upSertCustomerPlaceInfoService ?? new UpSertCustomerPlaceInfoService(context, dateTimeService, httpContextAccessor);
        }
    }

    private IUpSertOtherCallNumberService _upSertOtherCallNumberService;

    public IUpSertOtherCallNumberService upSertOtherCallNumberService
    {
        get
        {
            return _upSertOtherCallNumberService =
                _upSertOtherCallNumberService ?? new UpSertOtherCallNumberService(context, dateTimeService, httpContextAccessor);
        }
    }

    private IUpSertSocialNumberService _upSertSocialNumberService;

    public IUpSertSocialNumberService upSertSocialNumberService
    {
        get
        {
            return _upSertSocialNumberService =
                _upSertSocialNumberService ?? new UpSertSocialNumberService(context, DateTime.Now);
        }
    }

    private IGetAllSocialNumberWithUserIdService _getAllSocialNumberWithUserIdService;
    public IGetAllSocialNumberWithUserIdService getAllSocialNumberWithUserIdService
    {
        get
        {
            return _getAllSocialNumberWithUserIdService = _getAllSocialNumberWithUserIdService ??
                                                          new GetAllSocialNumberWithUserIdService(context);
        }
    }



    private IGetAllOtherCallNumberWithCustomerPlaceInfoIdService _getAllOtherCallNumberWithCustomerPlaceInfoIdService;
    public IGetAllOtherCallNumberWithCustomerPlaceInfoIdService getAllOtherCallNumberWithCustomerPlaceInfoIdService
    {
        get
        {
            return _getAllOtherCallNumberWithCustomerPlaceInfoIdService = _getAllOtherCallNumberWithCustomerPlaceInfoIdService ??
                                                                 new GetAllOtherCallNumberWithCustomerPlaceInfoIdService(
                                                                     context);
        }
    }

    private IUpsertCustomerPlaceMediaService _upsertCustomerPlaceMediaService;
    public IUpsertCustomerPlaceMediaService upsertCustomerPlaceMediaService
    {
        get
        {
            return _upsertCustomerPlaceMediaService = _upsertCustomerPlaceMediaService ?? new UpsertCustomerPlaceMediaService(context, dateTimeService);
        }
    }

    private IGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService
        _getAllLocationsPlaceOfCustomerWithCustomerInfoIdService;
    public IGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService getAllLocationsPlaceOfCustomerWithCustomerInfoIdService
    {
        get
        {
            return _getAllLocationsPlaceOfCustomerWithCustomerInfoIdService =
                _getAllLocationsPlaceOfCustomerWithCustomerInfoIdService ??
                new GetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService(context);
        }
    }

    private IGetAllOtherCallNumberWithCustomerPlaceInfoIdsService _getAllOtherCallNumberWithCustomerPlaceInfoIdsService;
    public IGetAllOtherCallNumberWithCustomerPlaceInfoIdsService getAllOtherCallNumberWithCustomerPlaceInfoIdsService
    {
        get
        {
            return _getAllOtherCallNumberWithCustomerPlaceInfoIdsService =
                _getAllOtherCallNumberWithCustomerPlaceInfoIdsService ??
                new GetAllOtherCallNumberWithCustomerPlaceInfoIdsService(context);
        }
    }

    private IGetAllSocialNumberWithCustomerPlaceInfoIdService _getAllSocialNumberWithCustomerPlaceInfoIdService;
    public IGetAllSocialNumberWithCustomerPlaceInfoIdService getAllSocialNumberWithCustomerPlaceInfoIdService
    {
        get
        {
            return _getAllSocialNumberWithCustomerPlaceInfoIdService =
                _getAllSocialNumberWithCustomerPlaceInfoIdService ??
                new GetAllSocialNumberWithCustomerPlaceInfoIdService(context);
        }
    }

    private IGetAllSocialNumberWithCustomerPlaceInfoIdsService _getAllSocialNumberWithCustomerPlaceInfoIdsService;
    public IGetAllSocialNumberWithCustomerPlaceInfoIdsService getAllSocialNumberWithCustomerPlaceInfoIdsService
    {
        get
        {
            return _getAllSocialNumberWithCustomerPlaceInfoIdsService =
                _getAllSocialNumberWithCustomerPlaceInfoIdsService ??
                new GetAllSocialNumberWithCustomerPlaceInfoIdsService(context);
        }
    }

    private IGetAllMediaWithCustomerPlaceInfoIdService _getAllMediaWithCustomerPlaceInfoIdService;
    public IGetAllMediaWithCustomerPlaceInfoIdService getAllMediaWithCustomerPlaceInfoIdService
    {
        get
        {
            return _getAllMediaWithCustomerPlaceInfoIdService = _getAllMediaWithCustomerPlaceInfoIdService ??
                                                                new GetAllMediaWithCustomerPlaceInfoIdService(context);
        }
    }

    private IGetAllMediaWithIdsService _getAllMediaWithIdsService;
    public IGetAllMediaWithIdsService getAllMediaWithIdsService
    {
        get
        {
            return _getAllMediaWithIdsService = _getAllMediaWithIdsService ?? new GetAllMediaWithIdsService(context);
        }
    }

    private IGetAllCustomersWithVisitorIdService _getAllCustomersWithVisitorIdService;

    public IGetAllCustomersWithVisitorIdService getAllCustomersWithVisitorIdService
    {
        get
        {
            return _getAllCustomersWithVisitorIdService = _getAllCustomersWithVisitorIdService ??
                                                          new GetAllCustomersWithVisitorIdService(context,
                                                              httpContextAccessor, mapper);
        }
    }

    private IGetAllCustomerPlaceInfoWithCustomerIdService _getAllCustomerPlaceInfoWithCustomerIdService;

    public IGetAllCustomerPlaceInfoWithCustomerIdService getAllCustomerPlaceInfoWithCustomerIdService
    {
        get
        {
            return _getAllCustomerPlaceInfoWithCustomerIdService = _getAllCustomerPlaceInfoWithCustomerIdService ??
                                                                   new GetAllCustomerPlaceInfoWithCustomerIdService(
                                                                       context, httpContextAccessor);
        }
    }

    private IGetFullNameCustomerWithCustomerIdService _getFullNameCustomerWithCustomerIdService;

    public IGetFullNameCustomerWithCustomerIdService getFullNameCustomerWithCustomerIdService
    {
        get
        {
            return _getFullNameCustomerWithCustomerIdService = _getFullNameCustomerWithCustomerIdService ??
                                                               new GetFullNameCustomerWithCustomerIdService(context);
        }
    }

    private IGetFullNameCustomerWithCustomerPlaceIdService _getFullNameCustomerWithCustomerPlaceIdService;
    public IGetFullNameCustomerWithCustomerPlaceIdService getFullNameCustomerWithCustomerPlaceIdService
    {
        get
        {
            return _getFullNameCustomerWithCustomerPlaceIdService = _getFullNameCustomerWithCustomerPlaceIdService ??
                                                               new GetFullNameCustomerWithCustomerPlaceIdService(
                                                                   context);
        }
    }

    private IGetPlaceNameWithCustomerPlaceIdService _getPlaceNameWithCustomerPlaceIdService;
    public IGetPlaceNameWithCustomerPlaceIdService getPlaceNameWithCustomerPlaceIdService
    {
        get
        {
            return _getPlaceNameWithCustomerPlaceIdService = _getPlaceNameWithCustomerPlaceIdService ??
                                                             new GetPlaceNameWithCustomerPlaceIdService(context);
        }
    }

    private IGetAllMediaWithCustomerPlaceInfoIdForPwaService _getAllMediaWithCustomerPlaceInfoIdForPwaService;
    public IGetAllMediaWithCustomerPlaceInfoIdForPwaService getAllMediaWithCustomerPlaceInfoIdForPwaService
    {
        get
        {
            return _getAllMediaWithCustomerPlaceInfoIdForPwaService =
                _getAllMediaWithCustomerPlaceInfoIdForPwaService ??
                new GetAllMediaWithCustomerPlaceInfoIdForPwaService(context);
        }
    }

    #region Statistics

    private IGetStatisticsByVisitorAndCityService _getStatisticsByVisitorAndCityService;
    public IGetStatisticsByVisitorAndCityService getStatisticsByVisitorAndCityService
    {
        get
        {
            return _getStatisticsByVisitorAndCityService = _getStatisticsByVisitorAndCityService ?? new GetStatisticsByVisitorAndCityService(context, dateTimeService);
        }
    }
    #endregion

    private IGetAllVisitorRegistrationStatisticsService? _getAllVisitorRegistrationStatisticsService;
    public IGetAllVisitorRegistrationStatisticsService GetAllVisitorRegistrationStatisticsService => _getAllVisitorRegistrationStatisticsService ??= new GetAllVisitorRegistrationStatisticsService(context);

    private IGetVisitorRegistrationStatisticsByVisitorId? _getVisitorRegistrationStatisticsByVisitorId;
    public IGetVisitorRegistrationStatisticsByVisitorId GetVisitorRegistrationStatisticsByVisitorId => _getVisitorRegistrationStatisticsByVisitorId ??= new GetVisitorRegistrationStatisticsByVisitorId(context, dateTimeService);

    private IUpsertCustomerRacoService? _upsertCustomerRacoService;
    public IUpsertCustomerRacoService UpsertCustomerRacoService => _upsertCustomerRacoService ??= new UpsertCustomerRacoService(context, httpContextAccessor, dateTimeService, userManager);

    private IUpsertCustomerPlaceInfoForRacoService? _upsertCustomerPlaceInfoForRacoService;
    public IUpsertCustomerPlaceInfoForRacoService UpsertCustomerPlaceInfoForRacoService => _upsertCustomerPlaceInfoForRacoService ??= new UpsertCustomerPlaceInfoForRacoService(context, httpContextAccessor, dateTimeService);
}