using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.RouteManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;

public class GetAllCountryProvinceCityAreaRouteService : IGetAllCountryProvinceCityAreaRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetAllCountryProvinceCityAreaRouteService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    private List<clsArea> GetAllAreaRoute(List<Guid?> lstCityId)
    {
        List<clsArea> lstAreaRoute = _context.Areas.OrderBy(x => x.Order).Include(x=>x.AreaTranslates).Include(x=>x.Routes).ThenInclude(x=>x.RouteTranslates)
            .Where(x => lstCityId.Contains(x.ProvinceCityId)).ToList();
        return lstAreaRoute;
    }

    private string GetSectionName(Guid? Item, int Level)
    {
        var parentId = _context.ProvinceCities
            .Where(x => x.ID == Item)
            .Select(x => x.ParentId).FirstOrDefault();
        string strSectionName = "";
        if (parentId != null)
        {
            Level++;
            return GetSectionName(parentId, Level);
        }
        switch (Level)
        {
            case 1:
                {
                    strSectionName = "country";
                    break;
                }
            case 2:
                {
                    strSectionName = "province";
                    break;
                }
            case 3:
                {
                    strSectionName = "city";
                    break;
                }
        }
        return strSectionName;
    }

    public ResultDto<List<ResultGetAllCountryProvinceCityAreaRouteDto>> GetAllCountryProvinceCityAreaRoute()
    {
        var languageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        List<ResultGetAllCountryProvinceCityAreaRouteDto> AllObj =
                _context.ProvinceCities.OrderBy(x => x.Priority).Select(item => new ResultGetAllCountryProvinceCityAreaRouteDto
                {
                    Id = item.ID,
                    //Name = item.Name,
                    Name = item.ProvinceCityTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                           item.ProvinceCityTranslates.FirstOrDefault(x => x.LanguageId == languageId).Name : item.Name,
                    ParentId = item.ParentId,
                }).AsEnumerable().Select(item => new ResultGetAllCountryProvinceCityAreaRouteDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    ParentId = item.ParentId,
                    SectionName = GetSectionName(item.ParentId, 1),
                    IsNode = (item.SectionName == "country" || item.SectionName == "province") ?
                        !_context.ProvinceCities.Any(x => x.ParentId == item.Id) : !_context.Areas.Any(x => x.ProvinceCityId == item.Id)
                }).ToList();
        List<Guid?> lstCityId = new List<Guid?>();
        foreach (var city in AllObj)
        {
            if (city.SectionName == "city")
            {
                lstCityId.Add(city.Id);
            }
        }
        List<clsArea> lstArea = GetAllAreaRoute(lstCityId);
        foreach (var item in lstArea)
        {
            AllObj.Add(new ResultGetAllCountryProvinceCityAreaRouteDto
            {
                Id = item.ID,
                Name = item.AreaTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                       item.AreaTranslates.FirstOrDefault(x => x.LanguageId == languageId).Name : item.Name,
                ParentId = item.ProvinceCityId,
                SectionName = "area",
                IsNode = !_context.Routes.Any(x => x.AreaId == item.ID)
            });
            if (item.Routes.Count != 0)
            {
                foreach (var route in item.Routes)
                {
                    AllObj.Add(new ResultGetAllCountryProvinceCityAreaRouteDto
                    {
                        Id = route.ID,
                        Name = route.RouteTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                               route.RouteTranslates.FirstOrDefault(x => x.LanguageId == languageId).Name : route.Name,
                        ParentId = item.ID,
                        SectionName = "route",
                        IsNode = true
                    });
                }
            }
        }
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllCountryProvinceCityAreaRouteDto>>()
        {
            Data = AllObj,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}