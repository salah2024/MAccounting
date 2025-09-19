using Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppVersion;
using Accounting.Application.Interface.Application.Users.Queries.GetCurrentStatusLoginVisitor;
using Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppAccessible;
using Accounting.Application.Interface.Application.Users.Commands.LoginUser;
using Accounting.Application.Interface.Application.Users.Queries.GetAllProvinceCityWithVisitorId;
using Accounting.Application.Interface.Application.Setting.Commands.GetStatusServer;
using Accounting.Application.Interface.Application.Users.Queries.GetAllAreaAndRouteWithCityId;
using Accounting.Application.Interface.Application.Customer.Commands.UpSert;
using Accounting.Application.Interface.Application.Customer.Commands.UpsertRaco;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using Accounting.Application.Interface.Application.Customer.Queries.GetCustomerWithMobileNumber;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSert;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
/*using Accounting.Application.Interface.Application.CustomerPlaceMedia.Commands.Insert;*/
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertSocialNumber;
using Accounting.Application.Interface.Application.Users.Queries.GetAllSocialNumberWithUserId;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomerWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Commands.Upsert;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithIds;
using Accounting.Application.Interface.Application.Statistics.GetStatisticsByVisitorAndCity;
using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerPlaceId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetPlaceNameWithCustomerPlaceId;
using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;
using Accounting.Application.Interface.Application.Users.Queries.GetAllVisitorRegistrationStatistics;
using Accounting.Application.Interface.Application.Users.Queries.GetVisitorRegistrationStatisticsByVisitorId;
using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Application;

public interface IApplicationFacad
{
    #region Setting

    IGetCurrentAppVersionService getCurrentAppVersionService { get; }

    IGetCurrentAppAccessibleService getCurrentAppAccessibleService { get; }

    ILoginUserInAppService loginUserInAppService { get; }

    IGetStatusServerService getStatusServerService { get; }

    IGetAllCustomerWithCustomerIdService getAllCustomerWithCustomerIdService { get; }

    IUpsertCustomerService UpsertCustomerService { get; }

    #endregion

    #region User

    IGetCurrentStatusLoginVisitorService getCurrentStatusLoginVisitorService { get; }

    IGetAllProvinceCityWithVisitorIdService getAllProvinceCityWithVisitorIdService { get; }

    IGetAllAreaAndRouteWithCityIdService getAllAreaAndRouteWithCityIdService { get; }

    IGetAllRegisterCustomerWithVisitorIdAndCityIdService getAllRegisterCustomerWithVisitorIdAndCityIdService { get; }

    IGetCustomerWithMobileNumberService getCustomerWithMobileNumberService { get; }

    IGetAllLocationsPlaceOfCustomerService getAllLocationsPlaceOfCustomerService { get; }

    IUpSertCustomerPlaceInfoService upSertCustomerPlaceInfoService { get;}

    IUpSertOtherCallNumberService upSertOtherCallNumberService { get;}

    IUpSertSocialNumberService upSertSocialNumberService { get; }

    IGetAllSocialNumberWithUserIdService getAllSocialNumberWithUserIdService { get; }

    IGetAllOtherCallNumberWithCustomerPlaceInfoIdService getAllOtherCallNumberWithCustomerPlaceInfoIdService { get; }

    IUpsertCustomerPlaceMediaService upsertCustomerPlaceMediaService { get; }

    IGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdService getAllLocationsPlaceOfCustomerWithCustomerInfoIdService { get; }

    IGetAllOtherCallNumberWithCustomerPlaceInfoIdsService getAllOtherCallNumberWithCustomerPlaceInfoIdsService { get; }
    IGetAllSocialNumberWithCustomerPlaceInfoIdService getAllSocialNumberWithCustomerPlaceInfoIdService { get; }

    IGetAllSocialNumberWithCustomerPlaceInfoIdsService getAllSocialNumberWithCustomerPlaceInfoIdsService { get; }

    IGetAllMediaWithCustomerPlaceInfoIdService getAllMediaWithCustomerPlaceInfoIdService { get; }

    IGetAllMediaWithIdsService getAllMediaWithIdsService { get; }

    IGetAllCustomersWithVisitorIdService getAllCustomersWithVisitorIdService { get; }

    IGetAllCustomerPlaceInfoWithCustomerIdService getAllCustomerPlaceInfoWithCustomerIdService { get; }

    IGetFullNameCustomerWithCustomerIdService getFullNameCustomerWithCustomerIdService { get; }

    IGetFullNameCustomerWithCustomerPlaceIdService getFullNameCustomerWithCustomerPlaceIdService { get; }

    IGetPlaceNameWithCustomerPlaceIdService getPlaceNameWithCustomerPlaceIdService { get; }

    IGetAllMediaWithCustomerPlaceInfoIdForPwaService  getAllMediaWithCustomerPlaceInfoIdForPwaService { get; }

    #endregion

    #region Statistics
    IGetStatisticsByVisitorAndCityService getStatisticsByVisitorAndCityService { get; }
    #endregion
    IGetAllVisitorRegistrationStatisticsService GetAllVisitorRegistrationStatisticsService { get; }

    IGetVisitorRegistrationStatisticsByVisitorId GetVisitorRegistrationStatisticsByVisitorId { get; }

    IUpsertCustomerRacoService UpsertCustomerRacoService { get; }

    IUpsertCustomerPlaceInfoForRacoService UpsertCustomerPlaceInfoForRacoService { get; }
}