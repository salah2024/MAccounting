using Accounting.Application.Dtos;
using Accounting.Application.Interface.OtherSection.FacadPattern.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.Application.Customer.Forms;
using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using Accounting.Application.Services.Application.Customer.Queries.GetCustomerWithMobileNumber;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Forms;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomerWithCustomerId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoIds;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Forms;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaByIds;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using Accounting.Application.Services.Application.Statistics.GetStatisticsByVisitorAndCity;
using Accounting.Application.Services.Application.Users.Forms;
using Accounting.Application.Services.Application.Users.Queries.GetAllAreaAndRouteWithCityId;
using Accounting.Application.Services.Application.Users.Queries.GetAllProvinceCityWithVisitorId;
using Accounting.Application.Services.Application.Users.Queries.GetCurrentStatusLoginVisitor;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuilds;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModel;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.Application.Customer.Commands.UpSert;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;
using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Common.Constants;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllPostForCustomer;
using Accounting.Common.IdentityToolkit;
using Accounting.Application.Services.UserSection.User.Queries.GetSocialTypeForInsertUser;
using Accounting.Application.Services.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ModifyProductStockToMax;
using Accounting.Application.Services.Application.Users.Queries.GetAllVisitorRegistrationStatistics;
using Accounting.Common.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Accounting.Application.Services.Application.Customer.Commands.UpsertRaco;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;

namespace EndPoint.Accounting.Areas.Application;

[Route("api/[controller]/[action]")]
[ApiController]
public class ApplicationController(
    IApplicationFacad applicationFacad,
    IProvinceCityFacad provinceCityFacad,
    IGuildsFacad guildsFacad,
    ICustomerPlaceInfoFacad customerPlaceInfoFacad,
    ICustomerFacad customerFacad,
    IHttpContextAccessor httpContextAccessor,
    IUserFacad userFacad,
    IPwaFacad pwaFacad,
    IAreaFacad areaFacad,
    IRouteFacad routeFacad,
    IDateTimeService dateTimeService,
    IVisitorFacad visitorFacad,
    IProductModelFacad productModelFacad,
    ISellFactorFacad sellFactorFacad,
    IDataBaseContext context,
    ILogger<ApplicationController> logger,
    IBaseInfoFacad baseInfoFacad) : ControllerBase
{
    private readonly IApplicationFacad _applicationFacad = applicationFacad;
    private readonly IProvinceCityFacad _provinceCityFacad = provinceCityFacad;
    private readonly IAreaFacad _areaFacad = areaFacad;
    private readonly IRouteFacad _routeFacad = routeFacad;
    private readonly IGuildsFacad _guildsFacad = guildsFacad;
    private readonly ICustomerPlaceInfoFacad _customerPlaceInfoFacad = customerPlaceInfoFacad;
    private readonly ICustomerFacad _customerFacad = customerFacad;
    private readonly IUserFacad _userFacad = userFacad;
    private readonly IPwaFacad _pwaFacad = pwaFacad;
    private readonly IVisitorFacad _visitorFacad = visitorFacad;
    private readonly IProductModelFacad _productModelFacad = productModelFacad;
    private readonly ISellFactorFacad _sellFactorFacad = sellFactorFacad;
    private readonly ILogger _logger = logger;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IBaseInfoFacad _baseInfoFacad = baseInfoFacad;

    [HttpGet]
    public ActionResult GetCurrentVersionApplication()
    {
        var result = _applicationFacad.getCurrentAppVersionService.GetCurrentAppVersion();
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetCurrentStatusLoginVisitor(RequestGetCurrentStatusLoginVisitorDto request)
    {
		//
        var result = _applicationFacad.getCurrentStatusLoginVisitorService.GetCurrentStatusLoginVisitor(request);
        return new JsonResult(result);
    }

    [HttpGet]
    public ActionResult GetCurrentAppAccessible()
    {
        var result = _applicationFacad.getCurrentAppAccessibleService.GetCurrentAppAccessibleDto();
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult CheckUserLoginInApp(UserLoginInAppFrm request)
    {
        var result = _applicationFacad.loginUserInAppService.CheckUserLoginInApp(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllProvinceCityWithVisitorId(RequestGetAllProvinceCityWithVisitorIdDto request)
    {
        var result =
            _applicationFacad.getAllProvinceCityWithVisitorIdService.GetAllProvinceCityWithVisitorId(request);
        return new JsonResult(result);
    }

    [HttpGet]
    public ActionResult GetStatusServer()
    {
        var result = _applicationFacad.getStatusServerService.GetStatusServer();
        return new JsonResult(result);
    }

    //[HttpPost]
    //public ActionResult GetAllProvinceCityWithVisitorId(List<RequestGetAllCustomerWithCustomerIdDto> request)
    //{
    //    var result =
    //        _applicationFacad.getAllCustomerWithCustomerIdService.GetAllCustomerWithCustomerId(request);
    //    return new JsonResult(result);
    //}

    [SemaphoreLock]
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultUpsertCustomerDto>>> UpsertCustomer(UpsertCustomerFrm request)
    {
        var result = await _applicationFacad.UpsertCustomerService.ExecuteAsync(request);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [SemaphoreLock]
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultUpsertCustomerRacoDto>>> UpsertCustomerRaco(UpsertCustomerRacoFrm request)
    {
        var result = await _applicationFacad.UpsertCustomerRacoService.ExecuteAsync(request);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpPost]
    public ActionResult GetAllAreaAndRouteWithCityId(RequestGetAllAreaAndRouteWithCityIdDto request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result =
            _applicationFacad.getAllAreaAndRouteWithCityIdService.GetAllAreaAndRouteWithCityId(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllRegisterCustomerWithVisitorIdAndCityId(
        RequestGetAllRegisterCustomerWithVisitorIdAndCityIdDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var result = _applicationFacad.getAllRegisterCustomerWithVisitorIdAndCityIdService
            .GetAllRegisterCustomerWithVisitorIdAndCityId(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public async Task<ActionResult> GetCustomerWithMobileNumber(RequestGetCustomerWithMobileNumberDto request)
    {
        var result = await _applicationFacad.getCustomerWithMobileNumberService.GetCustomerWithMobileNumber(request);
        return new JsonResult(result);
    }


    [HttpPost]
    public async Task<ActionResult> GetAllLocationsPlaceOfCustomer(RequestGetAllLocationsPlaceOfCustomerDto request)
    {
        var result =
            await _applicationFacad.getAllLocationsPlaceOfCustomerService
                .GetAllLocationsPlaceOfCustomerAsync(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public async Task<ActionResult> UpSertCustomerPlaceInfo(InsertNewCustomerPlaceInfoFrm request)
    {
        var result =
            await _applicationFacad.upSertCustomerPlaceInfoService.UpSertCustomerPlaceInfoAsync(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultUpsertCustomerPlaceInfoForRacoDto>>> UpsertCustomerPlaceInfoForRaco(RequestUpsertCustomerPlaceInfoForRacoDto request)
    {
        var result = await _applicationFacad.UpsertCustomerPlaceInfoForRacoService.ExecuteAsync(request);
        return Ok(result);
    }


    [HttpPost]
    public async Task<ActionResult> UpSertOtherCallNumber(RequestUpSertOtherCallNumberDto request)
    {
        var result =
            await _applicationFacad.upSertOtherCallNumberService.UpSertOtherCallNumberAsync(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public async Task<ActionResult> UpSertSocialNumber(InsertNewSocialNumberFrm request)
    {
        var result =
            await _applicationFacad.upSertSocialNumberService.UpSertSocialNumberAsync(request);
        return new JsonResult(result);
    }

    //[HttpPost]
    //public ActionResult UpSertSocialNumber(List<RequestGetAllSocialNumberWithUserIdDto> request)
    //{
    //    var result =
    //        _applicationFacad.getAllSocialNumberWithUserIdService.GetAllSocialNumberWithUserId(request);
    //    return new JsonResult(result);
    //}

    [HttpPost]
    public ActionResult GetAllOtherCallCustomerWithCustomerPlaceInfoId(
        RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdDto request)
    {
        var result =
            _applicationFacad.getAllOtherCallNumberWithCustomerPlaceInfoIdService
                .GetAllOtherCallNumberWithCustomerPlaceInfoId(request);

        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllSocialNumberWithCustomerPlaceInfoId(
        RequestGetAllSocialNumberWithCustomerPlaceInfoIdDto request)
    {
        var result =
            _applicationFacad.getAllSocialNumberWithCustomerPlaceInfoIdService
                .GetAllSocialNumberWithCustomerPlaceInfoId(request);

        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllOtherCallCustomerWithCustomerPlaceInfoIds(
        List<RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto> lstRequest)
    {
        var result =
            _applicationFacad.getAllOtherCallNumberWithCustomerPlaceInfoIdsService
                .GetAllOtherCallNumberWithCustomerPlaceInfoIds(lstRequest);

        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllSocialNumberWithSocialNumberIds(
        List<RequestGetAllSocialNumberWithCustomerPlaceInfoIdsDto> lstRequest)
    {
        var result =
            _applicationFacad.getAllSocialNumberWithCustomerPlaceInfoIdsService
                .GetAllSocialNumberWithCustomerPlaceInfoIds(lstRequest);

        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult UpsertCustomerPlaceMediaApp([FromForm] InsertCustomerPlaceMediaFrm request)
    {
        var result =
            _applicationFacad.upsertCustomerPlaceMediaService.UpsertCustomerPlaceMedia(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoId(
        List<RequestGetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdDto> request)
    {
        var result =
            _applicationFacad.getAllLocationsPlaceOfCustomerWithCustomerInfoIdService
                .GetAllLocationsPlaceOfCustomerWithCustomerPlaceInfoIdAsync(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllMediaWithCustomerPlaceInfoId(RequestGetAllMediaWithCustomerPlaceInfoIdDto request)
    {
        var result =
            _applicationFacad.getAllMediaWithCustomerPlaceInfoIdService.GetAllMediaWithCustomerPlaceInfoId(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public ActionResult GetAllMediaWithIds(List<RequestGetAllMediaWithIdsDto> request)
    {
        var result =
            _applicationFacad.getAllMediaWithIdsService.GetAllMediaWithIds(request);
        return new JsonResult(result);
    }

    [HttpPost]
    public async Task<ActionResult> GetStatisticsByVisitorAndCity(RequestGetStatisticsByVisitorAndCityDto request)
    {
        var result =
            await _applicationFacad.getStatisticsByVisitorAndCityService.GetStatisticsByVisitorAndCityAsync(request);
        return new JsonResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<ResultDto<DataForCreateCustomerDto>>> GetDataForCreateCustomer()
    {
        var model = new ResultDto<DataForCreateCustomerDto>()
        {
            IsSuccess = true,
            Data = new DataForCreateCustomerDto()
        };
        model.Data.Countries = await _provinceCityFacad.getAllCountriesService.GetAllCountryAsync();
        return Ok(model);
    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultGetAllCustomersWithVisitorIdDto>>> GetAllCustomersWithVisitorId(RequestGetAllCustomersWithVisitorIdDto request)
    {
        var model = new ResultDto<List<ResultGetAllCustomersWithVisitorIdDto>>()
        {
            IsSuccess = true,
            Data = new List<ResultGetAllCustomersWithVisitorIdDto>()
        };
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0  || request.PageSize > 100 ? 10 : request.PageSize;
        var result = await _applicationFacad.getAllCustomersWithVisitorIdService.GetAllCustomersWithVisitorIdAsync(request);
        model.Data = result.Data;
        model.ListCount = result.ListCount;
        model.Message = ConstantKeys.ListMessageCorrectly;
        return Ok(model);
    }

    //[HttpPost]
    //public async Task<ActionResult<ResultDto<List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto>>>>
    //    GetAllCustomersWithVisitorId(RequestGetAllCustomerPlaceInfoWithCustomerIdDto request)
    //{
    //    var model = new ResultDto<List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto>>()
    //    {
    //        IsSuccess = true,
    //        Data = new List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto>()
    //    };
    //    var result = await _applicationFacad.getAllCustomerPlaceInfoWithCustomerIdService
    //        .GetAllCustomerPlaceInfoWithCustomerIdAsync(request);
    //    model.Data = result.Data;
    //    return Ok(model);
    //}

    [HttpPost]
    public async Task<ActionResult<ResultDto<DataForCreateCustomerPlaceDto>>> GetDataForUpsertCustomerPlaceInfo(
        RequestGetCustomerPlaceWithCustomerPlaceIdDto request)
    {
        var result = new ResultDto<DataForCreateCustomerPlaceDto>()
        {
            Data = new DataForCreateCustomerPlaceDto()
        };

        if ((request.CustomerPlaceInfoId != null) ^ (request.CustomerId != null))
        {
            ParameterForFilterSearchDto pmfs = new ParameterForFilterSearchDto()
            {
                Parameters = "",
                SearchValue = ""
            };
            RequestGetAllGuildsDto req = new RequestGetAllGuildsDto()
            {
                Page = 1,
                PageSize = 1000,
                parameterAndSearchValue = pmfs
            };
            Guid customerId = request.CustomerId ?? Guid.Empty;
            Guid customerPlaceInfoId = request.CustomerPlaceInfoId ?? Guid.Empty;
            result.Data.Countries = await _provinceCityFacad.getAllCountriesService.GetAllCountryAsync();
            ResultDto<List<ResultGetAllGuildsDto>> resGuilds = await _guildsFacad.getAllGuildsService.GetAllGuilds(req);
            result.Data.GuildsList = resGuilds.Data;
            ResultDto<List<ResultGetAllCustomerPlaceInfoClassDto>> resClasses = await _customerPlaceInfoFacad.getAllCustomerPlaceInfoClassService.GetAllCustomerPlaceInfoClass();
            result.Data.ClassesList = resClasses.Data;
            if (request.CustomerId != null)
            {
                var resFullName =
                    await _applicationFacad.getFullNameCustomerWithCustomerIdService
                        .GetFullNameCustomerWithCustomerIdAsync(customerId);
                if (!resFullName.IsSuccess)
                {
                    result.Message = "User not found!";
                    return BadRequest(result);
                }
                result.Data.FullName = resFullName.Data;
            }

            if (request.CustomerPlaceInfoId != null)
            {
                var resFullName =
                    await _applicationFacad.getFullNameCustomerWithCustomerPlaceIdService
                        .GetFullNameCustomerWithCustomerPlaceIdAsync(customerPlaceInfoId);
                result.Data.FullName = resFullName.Data;
                result.Data.EditData = new EditData()
                {
                    CustomerPlace = await _pwaFacad.getCustomerPlaceWithCustomerPlaceIdService
                        .GetCustomerPlaceWithCustomerPlaceIdAsync(request)
                };
                result.Data.EditData.Provinces = await _provinceCityFacad.getAllProvinceWithCountryIdService.GetAllProvinceWithCountryIdAsync(result.Data.EditData.CustomerPlace.CountryId ?? Guid.Empty);
                result.Data.EditData.Cities = await _provinceCityFacad.getAllCityWithProvinceIdService.GetAllCityWithProvinceIdAsync(result.Data.EditData.CustomerPlace.ProvinceId ?? Guid.Empty);
                result.Data.EditData.Areas = await _areaFacad.getAllAreaWithCityIdService.GetAllAreaWithCityIdAsync(result.Data.EditData.CustomerPlace.CityId ?? Guid.Empty);
                result.Data.EditData.Routes = await _routeFacad.getAllRouteWithAreaIdService.GetAllRouteWithAreaIdAsync(result.Data.EditData.CustomerPlace.AreaId ?? Guid.Empty);
            }
            result.IsSuccess = true;
            result.Message = ConstantKeys.ListMessageCorrectly;
        }
        else
        {
            result.Message = "Exactly one of CustomerPlaceInfoId or CustomerId must be provided.";
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<DataForCreateCustomerPlaceRacoDto>>> GetDataForUpsertCustomerPlaceInfoForRaco(
        RequestGetCustomerPlaceRacoWithCustomerPlaceIdDto request)
    {
        var result = new ResultDto<DataForCreateCustomerPlaceRacoDto>
        {
            Data = new DataForCreateCustomerPlaceRacoDto()
        };

        if ((request.CustomerPlaceInfoId != null) ^ (request.CustomerId != null))
        {
            ParameterForFilterSearchDto pmfs = new ParameterForFilterSearchDto
            {
                Parameters = "",
                SearchValue = ""
            };
            RequestGetAllGuildsDto req = new RequestGetAllGuildsDto()
            {
                Page = 1,
                PageSize = 1000,
                parameterAndSearchValue = pmfs
            };
            Guid customerId = request.CustomerId ?? Guid.Empty;
            Guid customerPlaceInfoId = request.CustomerPlaceInfoId ?? Guid.Empty;
            result.Data.Guilds = await _guildsFacad.GetAllGuildsWithLanguageIdService.ExecuteAsync(request.LanguageId);
            result.Data.Classes = await _baseInfoFacad.GetAllClassesService.ExecuteAsync(request.LanguageId);
            if (request.CustomerId != null)
            {
                var resFullName =
                    await _applicationFacad.getFullNameCustomerWithCustomerIdService
                        .GetFullNameCustomerWithCustomerIdAsync(customerId);
                if (!resFullName.IsSuccess)
                {
                    result.Message = "User not found!";
                    return BadRequest(result);
                }
                result.Data.FullName = resFullName.Data;
            }

            if (request.CustomerPlaceInfoId != null)
            {
                var resFullName =
                    await _applicationFacad.getFullNameCustomerWithCustomerPlaceIdService
                        .GetFullNameCustomerWithCustomerPlaceIdAsync(customerPlaceInfoId);
                result.Data.FullName = resFullName.Data;
                result.Data.CustomerPlace = await _pwaFacad.GetCustomerPlaceRacoWithCustomerPlaceIdService
                    .ExecuteAsync(request);
            }
            result.IsSuccess = true;
        }
        else
        {
            result.Message = "Exactly one of CustomerPlaceInfoId or CustomerId must be provided.";
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<DataForCreateCustomerPlacePersonnelDto>>>
        GetDataForCreateCustomerPlacePersonnel(Guid customerPlaceInfoId)
    {
        var resCustomerFullName =
            await _applicationFacad.getFullNameCustomerWithCustomerPlaceIdService
                .GetFullNameCustomerWithCustomerPlaceIdAsync(customerPlaceInfoId);
        var resCustomerPlaceName =
            await _applicationFacad.getPlaceNameWithCustomerPlaceIdService.GetPlaceNameWithCustomerPlaceIdAsync(
                customerPlaceInfoId);
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var languageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var model = new ResultDto<DataForCreateCustomerPlacePersonnelDto>()
        {
            IsSuccess = true,
            Data = new DataForCreateCustomerPlacePersonnelDto()
        };
        ResultGetTokenDto resultGetTokenDto = new()
        {
            LanguageId = languageId.ToString(),
            UserId = userId.ToString()
        };
        RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdDto customerPlaceId = new()
        {
            CustomerPlaceInfoId = customerPlaceInfoId
        };
        model.Data.CustomerFullName = resCustomerFullName.Data;
        model.Data.CustomerPlaceName = resCustomerPlaceName.Data;
        ResultDto<List<ResultGetAllPostForCustomerDto>> resultGetAllPost =
            await _customerFacad.getAllPostForCustomerService.GetAllPostForCustomer(resultGetTokenDto);
        model.Data.Posts = resultGetAllPost.Data;
        ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdDto>> resultGetAllPersonnel =
            await _applicationFacad.getAllOtherCallNumberWithCustomerPlaceInfoIdService
                .GetAllOtherCallNumberWithCustomerPlaceInfoId(customerPlaceId);
        model.Data.PlaceInfoAllPersonnel = resultGetAllPersonnel.Data;
        return Ok(model);
    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<DataForCreateCustomerPlaceSocialNumberDto>>>
        GetDataForCreateCustomerPlaceSocialNumber(Guid customerPlaceInfoId)
    {

        var model = new ResultDto<DataForCreateCustomerPlaceSocialNumberDto>()
        {
            IsSuccess = true,
            Data = new DataForCreateCustomerPlaceSocialNumberDto()
        };
        RequestGetAllSocialNumberWithCustomerPlaceInfoIdDto customerPlaceId = new()
        {
            CustomerPlaceInfoId = customerPlaceInfoId
        };
        var resCustomerFullName =
            await _applicationFacad.getFullNameCustomerWithCustomerPlaceIdService
                .GetFullNameCustomerWithCustomerPlaceIdAsync(customerPlaceInfoId);
        var resCustomerPlaceName =
            await _applicationFacad.getPlaceNameWithCustomerPlaceIdService.GetPlaceNameWithCustomerPlaceIdAsync(
                customerPlaceInfoId);
        ResultDto<List<ResultGetSocialTypeForInsertUserDto>> resGetSocialType =
            await _userFacad.getSocialTypeForInsertUserService.GetSocialTypeForInsertUser();
        ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdDto>> resGetSocialNumber = await _applicationFacad
            .getAllSocialNumberWithCustomerPlaceInfoIdService
            .GetAllSocialNumberWithCustomerPlaceInfoId(customerPlaceId);
        model.Data.CustomerFullName = resCustomerFullName.Data;
        model.Data.CustomerPlaceName = resCustomerPlaceName.Data;
        model.Data.SocialTypes = resGetSocialType.Data;
        model.Data.SocialNumbers = resGetSocialNumber.Data;
        return Ok(model);
    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<DataForUpsertCustomerPlaceMediaDto>>> GetDataForUpsertCustomerPlaceMedia(Guid customerPlaceInfoId)
    {
        var model = new ResultDto<DataForUpsertCustomerPlaceMediaDto>()
        {
            IsSuccess = true,
            Data = new DataForUpsertCustomerPlaceMediaDto()
        };
        var resCustomerFullName = await _applicationFacad.getFullNameCustomerWithCustomerPlaceIdService.GetFullNameCustomerWithCustomerPlaceIdAsync(customerPlaceInfoId);
        var resCustomerPlaceName = await _applicationFacad.getPlaceNameWithCustomerPlaceIdService.GetPlaceNameWithCustomerPlaceIdAsync(customerPlaceInfoId);
        ResultDto<List<ResultMediaTypeForCustomerMediaDto>> resGetMediaType = _customerFacad.getMediaTypeForCustomerMediaService.GetMediaTypeForCustomerMedia();
        model.Data.CustomerFullName = resCustomerFullName.Data;
        model.Data.CustomerPlaceName = resCustomerPlaceName.Data;
        model.Data.MediaTypes = resGetMediaType.Data;
        return Ok(model);

    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<GetDataForShowAllCustomerPlaceInfoByCustomerIdDto>>> GetDataForShowAllCustomerPlaceInfoByCustomerId(Guid customerId)
    {
        var model = new ResultDto<GetDataForShowAllCustomerPlaceInfoByCustomerIdDto>()
        {
            IsSuccess = true,
            Data = new GetDataForShowAllCustomerPlaceInfoByCustomerIdDto()
        };

        ResultDto<List<ResultGetAllCustomerPlaceInfoWithCustomerIdDto>> resGetAllCustomerPlaceInfo = await
            _applicationFacad.getAllCustomerPlaceInfoWithCustomerIdService
                .GetAllCustomerPlaceInfoWithCustomerIdAsync(new RequestGetAllCustomerPlaceInfoWithCustomerIdDto()
                {
                    CustomerId = customerId
                });

        var resCustomerFullName =
            await _applicationFacad.getFullNameCustomerWithCustomerIdService
                .GetFullNameCustomerWithCustomerIdAsync(customerId);
        model.Data.PlaceInfos = resGetAllCustomerPlaceInfo.Data;
        model.Data.FullNameCustomer = resCustomerFullName.Data;
        return Ok(model);

    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<GetAllDataCustomerPlaceMediaByCustomerPlaceIdDto>>> GetAllDataCustomerPlaceMediaByCustomerPlaceId(Guid customerPlaceId)
    {
        var model = new ResultDto<GetAllDataCustomerPlaceMediaByCustomerPlaceIdDto>()
        {
            IsSuccess = true,
            Data = new GetAllDataCustomerPlaceMediaByCustomerPlaceIdDto()
        };
        var resPhoto = await _applicationFacad.getAllMediaWithCustomerPlaceInfoIdForPwaService
            .GetAllMediaWithCustomerPlaceInfoIdForPwaAsync(new RequestGetAllMediaWithCustomerPlaceInfoIdForPwaDto
            {
                CustomerPlaceInfoId = customerPlaceId
            }, "/image");
        var resVideo = await _applicationFacad.getAllMediaWithCustomerPlaceInfoIdForPwaService
            .GetAllMediaWithCustomerPlaceInfoIdForPwaAsync(new RequestGetAllMediaWithCustomerPlaceInfoIdForPwaDto
            {
                CustomerPlaceInfoId = customerPlaceId
            }, "/video");
        model.Data.PlaceMediaPhoto = resPhoto;
        model.Data.PlaceMediaVideo = resVideo;
        return Ok(model);

    }

    [HttpPost]
    public async Task<ActionResult<ResultDto<GetDataForUpsertCustomerDto>>> GetDataForUpsertCustomer(RequestGetCustomerInfoWithMobileNumberDto request)
    {
        var result = new ResultDto<GetDataForUpsertCustomerDto>()
        {
            Data = new()
        };
        //model.Data.DoesMobileExist = await _pwaFacad.doesMobileExistService.DoesMobileExist(request);
        var checkCustomerMobile = await _pwaFacad.doesMobileExistService.DoesMobileExist(request);
        result.Data.DoesMobileExist = checkCustomerMobile.DoesMobileExist;
        // آیا شماره تلفن از قبل وجود دارد ؟
        if (result.Data.DoesMobileExist)
        {
            if (checkCustomerMobile.IsConfirm)
            {
                result.Message = "این کاربر قبلا تایید شده است و قابل ویرایش نیست";
                return BadRequest(result);
            }

            // آیا این مشتری به ویزیتور داخل سیستم تعلق دارد ؟
            else if (checkCustomerMobile is { IsCreatorIdNull: false, CustomerBelongsToCurrentVisitor: false })
            {
                result.Message = $"این مشتری متعلق به ویزیتور ( {checkCustomerMobile.customerVisitorFullName} ) می‌باشد";
                return BadRequest(result);
            }
            result.Data.CustomerInfo = await _pwaFacad.getCustomerInfoWithMobileNumberService.GetCustomerInfoWithMobileNumber(request);
        }

        result.IsSuccess = true;
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<ResultDto<GetDataForShowUpsertCustomerPageDto>>> GetDataForShowUpsertCustomerPage()
    {
        var model = new ResultDto<GetDataForShowUpsertCustomerPageDto>()
        {
            IsSuccess = true,
            Data = new GetDataForShowUpsertCustomerPageDto()
        };
        model.Data.Countries = await _provinceCityFacad.getAllCountriesService.GetAllCountryAsync();
        return Ok(model);
    }

    [HttpGet]
    public async Task<ActionResult<ResultDto<DataForRegistrationStatisticsDto>>> GetDataForVisitorRegistrationCount([Range(10, 30)] byte previousDaysCount)
    {
        var result = new ResultDto<DataForRegistrationStatisticsDto>()
        {
            IsSuccess = true,
            Data = new DataForRegistrationStatisticsDto()
        };

        result.Data.VisitorRegistrationStatistics = new VisitorRegistrationStatistics
        {
            PreviousDayNames = _dateTimeService.GetPreviousDayNames(previousDaysCount),
            RegistrationCount = await _userFacad.GetVisitorRegistrationStatisticsByPreviousDaysService.ExecuteAsync(previousDaysCount)
        };
        return Ok(result);
    }

    /// <summary>
    /// نمایش آمار کل ثبت نامی ویزیتور ها
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultGetAllVisitorRegistrationStatisticsDto>>> ShowAllVisitorRegistrationStatistics(RequestGetAllVisitorRegistrationStatisticsDto request)
    {
        var result = new ResultDto<ResultGetAllVisitorRegistrationStatisticsDto>()
        {
            IsSuccess = true,
            Data = await _applicationFacad.GetAllVisitorRegistrationStatisticsService.ExecuteAsync(request)
        };
        return Ok(result);
    }

    /// <summary>
    /// گرفتن آمار ثبت نام یک ویزیتور خاص
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<ResultDto<GetDataForVisitorRegistrationStatisticsDto>>> GetVisitorRegistrationStatistics(Guid visitorId, [Range(10, 30)] byte previousDaysCount)
    {
        var result = new ResultDto<GetDataForVisitorRegistrationStatisticsDto>()
        {
            Data = new GetDataForVisitorRegistrationStatisticsDto()
        };

        var visitorFullName = await _visitorFacad.GetVisitorFullName.ExecuteAsync(visitorId);
        if (visitorFullName is null)
        {
            result.Message = "Visitor was not found";
            return result;
        }

        result.IsSuccess = true;
        result.Data.VisitorFullName = visitorFullName;
        result.Data.PreviousDayNames = _dateTimeService.GetPreviousDayNames(previousDaysCount);
        result.Data.RegistrationCount = await _applicationFacad.GetVisitorRegistrationStatisticsByVisitorId.ExecuteAsync(previousDaysCount, visitorId);
        return Ok(result);
    }

    /// <summary>
    /// تغییر موجودی به آخرین قیمت
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> ModifyStockToMax(RequestModifyProductStockToMaxDto request)
    {
        var result = await _sellFactorFacad.ModifyProductStockToMaxService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// گرفتن لیست محصولات
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultGetProductModelsAndOtherDataForPageDto>>> GetProductModels(RequestGetProductModelsDto request)
    {
        var result = await _productModelFacad.GetProductModelsService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// تعداد آیتم های داخل پیش فاکتور کاربر داخل سیستم
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetInvoiceDraftCount()
    {
        var result = await _sellFactorFacad.GetUserInvoiceDraftCountService.ExecuteAsync();
        return Ok(result);
    }

    // بررسی کد جهان پیوند با پایگاه داده برنامه خودمان
    [HttpGet]
    public async Task<ActionResult> CheckOurJpProductIdsWithJpDb()
    {
        var query1 = @"
            SELECT 1
            FROM [ServicePrice]
            GROUP BY ServiceId
            HAVING COUNT(*) = 2;
        "
        ;

        await using (var connection = new SqlConnection(ConstantKeys.JpConnectionString))
        {
            await connection.OpenAsync();

            await using (var command = new SqlCommand(query1, connection))
            {
                var result = await command.ExecuteScalarAsync();

                if (result != null)
                {
                    return Ok(false);
                }
            }
        }

        // لیست برای ذخیره آیدی‌ها
        List<int> ids = new List<int>();

        // کوئری SQL
        string query = "SELECT [Id] FROM [StoreServiceDef]";

        try
        {
            // ایجاد اتصال به دیتابیس
            await using var connection = new SqlConnection(ConstantKeys.JpConnectionString);
            // ایجاد فرمان SQL
            await using var command = new SqlCommand(query, connection);
            // باز کردن اتصال
            await connection.OpenAsync();

            // اجرای کوئری و دریافت دیتا
            await using var reader = await command.ExecuteReaderAsync();
            // خواندن نتایج
            while (await reader.ReadAsync())
            {
                // اضافه کردن آیدی به لیست
                ids.Add(reader.GetInt32(reader.GetOrdinal("Id")));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        var ourJpProductIds = await context.ProductModels
            .Where(x => x.JpProductId != null)
            .Select(x => new
            {
                JpProductId = x.JpProductId!.Value
            })
            .Select(x => x.JpProductId).ToListAsync();

        // پیدا کردن مقادیری که در لیست دوم هستند ولی در لیست اول نیستند
        List<int> notInList1 = ourJpProductIds.Except(ids).ToList();

        //
        foreach (var id in ourJpProductIds)
        {
            if (!ids.Any(x => x == id))
            {
                return Ok(false);
            }
        }

        List<int> notInList2 = ids.Except(ourJpProductIds).ToList();

        return Ok(!notInList1.Any());
    }

    /// <summary>
    /// به روز رسانی موجودی و قیمت محصولات
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult> UpdateProductModelStockAndPriceAndTitle()
    {
        var defList = new List<StoreServiceDef>();
        var priceList = new List<ServicePrice>();
        var productTitles = new Dictionary<int, string>();

        try
        {
            // کوئری SQL
            string query = "select ID, Income, Outcome, ServicePriceID, StoreID from [StoreServiceDef] where [ServicePriceID] is not null and [StoreID] is not null";

            string query1 = "select ID, TheLPSP, ServiceId from ServicePrice";

            string query2 = "select ID, Title from Service";

            // ایجاد اتصال به دیتابیس
            await using (var connection = new SqlConnection(ConstantKeys.JpConnectionString))
            {
                // ایجاد فرمان SQL
                await using (var command = new SqlCommand(query, connection))
                {
                    // باز کردن اتصال
                    await connection.OpenAsync();

                    // اجرای کوئری و دریافت دیتا
                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        // خواندن نتایج
                        while (await reader.ReadAsync())
                        {
                            // اضافه کردن آیدی به لیست
                            var id = reader.GetInt32(reader.GetOrdinal("ID"));
                            var income = reader.GetDouble(reader.GetOrdinal("Income"));
                            var outcome = reader.GetDouble(reader.GetOrdinal("Outcome"));
                            var servicePriceId = reader.GetInt32(reader.GetOrdinal("ServicePriceID"));
                            var storeId = reader.GetInt32(reader.GetOrdinal("StoreID"));
                            defList.Add(new StoreServiceDef()
                            {
                                Id = id,
                                Income = (int)income,
                                Outcome = (int)outcome,
                                ServicePriceId = servicePriceId,
                                StoreId = storeId
                            });
                        }
                    }
                }
            }

            // ایجاد اتصال به دیتابیس
            await using (var connection = new SqlConnection(ConstantKeys.JpConnectionString))
            {
                // ایجاد فرمان SQL
                await using (var command = new SqlCommand(query1, connection))
                {
                    // باز کردن اتصال
                    await connection.OpenAsync();

                    // اجرای کوئری و دریافت دیتا
                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        // خواندن نتایج
                        while (await reader.ReadAsync())
                        {
                            // اضافه کردن آیدی به لیست
                            var id = reader.GetInt32(reader.GetOrdinal("ID"));
                            decimal? price = null; // مقدار nullable
                            int columnIndex = reader.GetOrdinal("TheLPSP");
                            var serviceId = reader.GetInt32(reader.GetOrdinal("ServiceID"));

                            if (!reader.IsDBNull(columnIndex))
                            {
                                price = reader.GetDecimal(columnIndex);
                            }
                            priceList.Add(new ServicePrice()
                            {
                                Id = id,
                                Price = price,
                                ServiceId = serviceId
                            });
                        }
                    }
                }
            }

            // ایجاد اتصال به دیتابیس
            await using (var connection = new SqlConnection(ConstantKeys.JpConnectionString))
            {
                // ایجاد فرمان SQL
                await using (var command = new SqlCommand(query2, connection))
                {
                    // باز کردن اتصال
                    await connection.OpenAsync();

                    // اجرای کوئری و دریافت دیتا
                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        // خواندن نتایج
                        while (await reader.ReadAsync())
                        {
                            // اضافه کردن آیدی به لیست
                            var id = reader.GetInt32(reader.GetOrdinal("ID"));
                            var title = reader.GetString(reader.GetOrdinal("Title"));
                            productTitles.Add(id, title);
                        }
                    }
                }
            }

            var productModels = await context.ProductModels
                .Where(x => x.JpProductId != null)
                .ToListAsync();

            foreach (var productModel in productModels)
            {
                int jpId = productModel.JpProductId!.Value;
                var def = defList.Single(x => x.Id == productModel.JpProductId);
                var items = defList
                    .Where(x => x.StoreId != 5)
                    .Where(x => x.ServicePriceId == def.ServicePriceId).ToList();
                if (!items.Any() || items.Count > 1)
                {
                    return Ok(false);
                }

                var price = priceList.Single(x => x.Id == items[0].ServicePriceId);
                if (price.Price is null)
                {
                    return Ok(false);
                }

                if (productTitles.TryGetValue(price.ServiceId, out var productTitle))
                {
                    productModel.JpProductTitle = productTitle;
                }
                else
                {
                    return Ok(false);
                }
                var stock = items[0].Income - items[0].Outcome;
                productModel.SellPrice = price.Price!.Value;
                productModel.StockQuantity = stock;
            }

            await context.SaveChangesAsync();

            return Ok(true);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}

public class StoreServiceDef
{
    public int Id { get; set; }

    public int ServicePriceId { get; set; }

    public int Income { get; set; }

    public int Outcome { get; set; }

    public int StoreId { get; set; }
}

public class ServicePrice
{
    public int Id { get; set; }

    public decimal? Price { get; set; }

    public int ServiceId { get; set; }
}