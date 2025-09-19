using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;
using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Forms;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;
using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.RouteManagement.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class ProvinceCityController : ControllerBase
{
    private readonly IProvinceCityFacad _provinceCityFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public ProvinceCityController(IProvinceCityFacad provinceCityFacad
        , IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _provinceCityFacad = provinceCityFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }


    [HttpGet]
    [Route("GetAllProvinceCitysFieldsForFilterSearch")]
    public ActionResult GetAllProvinceCitysForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "ProvinceCitysList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProvinceCitys")]
    public ActionResult GetAllProvinceCitys(RequestAllProvinceCityDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllProvinceCityDto>> Result =
            _provinceCityFacad.getAllProvinceCityService.GetAllProvinceCity(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCountries")]
    public ActionResult GetAllCountries(RequestAllProvinceCityDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.ProvinceCityId = null;
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllProvinceCityDto>> Result =
            _provinceCityFacad.getAllProvinceCityService.GetAllProvinceCity(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllProvinces")]
    public ActionResult GetAllProvinces(RequestAllProvinceCityDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllProvinceCityDto>> Result =
            _provinceCityFacad.getAllProvinceCityService.GetAllProvinceCity(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetProvinceCityWithId")]
    public ActionResult GetProvinceCityWithId(RequestProvinceCityDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultProvinceCityDto> Result =
            _provinceCityFacad.getProvinceCityWithIdService.GetProvinceCityWithId(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCities")]
    public ActionResult GetAllCities(RequestAllProvinceCityDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllProvinceCityDto>> Result =
            _provinceCityFacad.getAllProvinceCityService.GetAllProvinceCity(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewCountry")]
    public async Task<ActionResult> AddNewCountry(NewProvinceCityFrm reqFrm)
    {
        reqFrm.ParentId = null;
        var result = await _provinceCityFacad.InsertNewProvinceCityService.ExecuteAsync(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("AddNewProvinceCity")]
    public async Task<ActionResult> AddNewProvinceCity(NewProvinceCityFrm reqFrm)
    {
        var result = await _provinceCityFacad.InsertNewProvinceCityService.ExecuteAsync(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("ChangeProvinceCityPriority")]
    public ActionResult ChangeProvinceCityPriority(RequestProvinceCityChangePriorityDto reqFrm)
    {
        ResultDto Result = _provinceCityFacad.changeProvinceCityPriorityService.ChangeProvinceCityPriority(reqFrm);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllCountriesForCombo")]
    public ActionResult GetAllCountriesForCombo()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        RequestAllCountryProvinceCityForComboDto Request = new RequestAllCountryProvinceCityForComboDto
        {
            ProvinceCityId = null
        };
        ResultDto<List<ResultAllCountryProvinceCityForComboDto>> Result = _provinceCityFacad.getAllCountryOrProvinceForCombo.GetAllCountryOrProvinceForCombo(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllProvinceForCombo")]
    public ActionResult GetAllProvinceForCombo(RequestAllCountryProvinceCityForComboDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultAllCountryProvinceCityForComboDto>> Result = _provinceCityFacad.getAllCountryOrProvinceForCombo.GetAllCountryOrProvinceForCombo(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCityForCombo")]
    public ActionResult GetAllCityForCombo(RequestAllCountryProvinceCityForComboDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultAllCountryProvinceCityForComboDto>> Result = _provinceCityFacad.getAllCountryOrProvinceForCombo.GetAllCountryOrProvinceForCombo(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateProvinceCity")]
    public ActionResult UpdateProvinceCity(UpdateProvinceCityFrm Request)
    {
        ResultDto Result = _provinceCityFacad.updateProvinceCityService.UpdateProvinceCity(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteProvinceCity")]
    public ActionResult DeleteProvinceCity(RequestDeleteProvinceCityDto Request)
    {
        ResultDto Result = _provinceCityFacad.deleteProvinceCityService.DeleteProvinceCity(Request);
        return new JsonResult(Result);
    }
        
    [HttpPost]
    [Route("ViewProvinceCityDetails")]
    public ActionResult ViewProvinceCityDetails(RequestProvinceCityForDetailsDto Request)
    {
        ResultDto<ResultProvinceCityForDetailsDto> Result = _provinceCityFacad.viewProvinceCityDetailsService.ViewProvinceCityDetails(Request);
        return new JsonResult(Result);
    }
}