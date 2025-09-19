using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.InsertProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.UpdateProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCityWithProvinceId;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountries;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceWithCountryId;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetCountriesProvincesCitiesInTree;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Routing;

public interface IProvinceCityFacad
{
    IInsertNewProvinceCityService InsertNewProvinceCityService { get; }
    IGetAllProvinceCityService getAllProvinceCityService { get; }
    IChangeProvinceCityPriorityService changeProvinceCityPriorityService { get; }
    IGetAllCountryProvinceCityForComboService getAllCountryOrProvinceForCombo { get; }
    IUpdateProvinceCityService updateProvinceCityService { get; }
    IDeleteProvinceCityService deleteProvinceCityService { get; }
    IGetProvinceCityWithIdService getProvinceCityWithIdService { get; }
    IViewProvinceCityDetailsService viewProvinceCityDetailsService { get; }
    IGetCountriesProvincesCitiesInTreeService GetCountriesProvincesCitiesInTreeService { get; }
    IGetAllCountriesService getAllCountriesService { get; }
    IGetAllProvinceWithCountryIdService getAllProvinceWithCountryIdService { get; }
    IGetAllCityWithProvinceIdService getAllCityWithProvinceIdService { get; }
}