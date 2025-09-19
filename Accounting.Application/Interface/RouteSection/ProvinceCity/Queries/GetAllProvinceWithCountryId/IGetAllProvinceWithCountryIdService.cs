namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceWithCountryId;

public interface IGetAllProvinceWithCountryIdService
{
    Task<Dictionary<Guid, string>> GetAllProvinceWithCountryIdAsync(Guid countryId);
}