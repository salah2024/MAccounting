namespace Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteWithAreaId;

public interface IGetAllRouteWithAreaIdService
{
    Task<Dictionary<Guid, string>> GetAllRouteWithAreaIdAsync(Guid areaId);
}