namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCityWithProvinceId;

public interface IGetAllCityWithProvinceIdService
{
    Task<Dictionary<Guid, string>> GetAllCityWithProvinceIdAsync(Guid provinceId);
}