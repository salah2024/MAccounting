namespace Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;

public interface IGetAllAreaWithCityIdService
{
    Task<Dictionary<Guid, string>> GetAllAreaWithCityIdAsync(Guid areaId);
}