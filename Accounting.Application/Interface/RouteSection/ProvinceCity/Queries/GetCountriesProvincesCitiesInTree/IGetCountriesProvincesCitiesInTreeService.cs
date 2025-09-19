namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetCountriesProvincesCitiesInTree;

public interface IGetCountriesProvincesCitiesInTreeService
{
    Task<object> ExecuteAsync(Guid userLanguageId);
}