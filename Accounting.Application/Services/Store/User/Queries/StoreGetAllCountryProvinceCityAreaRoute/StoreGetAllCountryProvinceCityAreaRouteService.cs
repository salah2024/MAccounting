using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;

public class StoreGetAllCountryProvinceCityAreaRouteService: IStoreGetAllCountryProvinceCityAreaRouteService
{
    private readonly IDataBaseContext _context;
    public StoreGetAllCountryProvinceCityAreaRouteService(IDataBaseContext context)
    {
        _context = context;
    }
    private List<clsArea> GetAllAreaRoute(List<Guid?> lstCityId)
    {
        List<clsArea> lstAreaRoute = _context.Areas.Include(x => x.Routes).Where(x => lstCityId.Contains(x.ProvinceCityId)).ToList();
        return lstAreaRoute;
    }
    private string GetSectionName(Guid? Item, int Level)
    {
        clsProvinceCity ProvinceCity = _context.ProvinceCities.Where(x => x.ID == Item).FirstOrDefault();
        string strSectionName = "";
        if (ProvinceCity != null)
        {
            Level++;
            return GetSectionName(ProvinceCity.ParentId, Level);
        }
        else
        {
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
                default:
                    break;
            }
        }
        return strSectionName;
    }
    public ResultDto<List<ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto>> GetAllCountryProvinceCityAreaRoute()
    {
        List<ResultStoreGetAllCountryProvinceCityAreaRouteDto> AllObj =
            _context.ProvinceCities.Select(item => new ResultStoreGetAllCountryProvinceCityAreaRouteDto
            {
                Id = item.ID,
                id = item.ID.ToString()+"_prci",
                text = item.Name,
                parent = (item.ParentId==null || item.ParentId == new Guid()) ? "#":item.ParentId.ToString() + "_prci",
                ParentId = item.ParentId
            }).ToList();
        foreach (var item in AllObj)
        {
            item.SectionName = GetSectionName(item.ParentId, 1);
        }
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
            AllObj.Add(new ResultStoreGetAllCountryProvinceCityAreaRouteDto
            {
                Id = item.ID,
                id= item.ID.ToString()+ "_area",
                text = item.Name,
                parent = item.ProvinceCityId.ToString() + "_prci",
            }); 
            if (item.Routes.Count != 0)
            {
                foreach (var route in item.Routes)
                {
                    AllObj.Add(new ResultStoreGetAllCountryProvinceCityAreaRouteDto
                    {
                        Id = route.ID,
                        id= route.ID.ToString()+"_route",
                        text = route.Name,
                        parent = item.ID.ToString() + "_area",
                    });
                }
            }
        }

        List<ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto> lstNewObj =
            new List<ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto>();
        foreach (var item in AllObj)
        {
            ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto a = new ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto
            {
                id = item.id,
                text = item.text,
                parent = item.parent
            };
            lstNewObj.Add(a);
        }
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto>>()
        {
            Data = lstNewObj,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}

public class ResultStoreGetAllCountryProvinceCityAreaRouteDto
{
    public Guid Id { get; set; }
    public string id { get; set; }
    public string text { get; set; }
    public string parent { get; set; }
    public string SectionName { get; set; }
    public Guid? ParentId { get; set; }
}
public class ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto
{
    public string id { get; set; }
    public string text { get; set; }
    public string parent { get; set; }
}