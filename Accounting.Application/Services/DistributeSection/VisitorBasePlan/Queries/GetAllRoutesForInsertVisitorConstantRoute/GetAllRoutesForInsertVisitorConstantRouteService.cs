using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Queries.GetAllRoutesForInsertVisitorPlan;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Queries.GetAllRoutesForInsertVisitorConstantRoute;
public class GetAllRoutesForInsertVisitorConstantRouteService(IDataBaseContext context) : IGetAllRoutesForInsertVisitorPlanService
{
    private IDataBaseContext _context= context;

    public IEnumerable<clsProvinceCity> GetHierarchy()
    {
        var allItems = _context.ProvinceCities.ToList();
        return BuildHierarchy(allItems, null);
    }
    public static List<clsProvinceCity> BuildHierarchy(IEnumerable<clsProvinceCity> source, Guid? parentId = null)
    {
        return source
            .Where(item => item.ParentId == parentId)
            .Select(item => new clsProvinceCity
            {
                ID = item.ID,
                Name = item.Name,
                Des = item.Des,
                Priority = item.Priority,
                ParentId = item.ParentId,
                Parent = null,
                Children = BuildHierarchy(source, item.ID)
            })
            .ToList();
    }
    public ResultDto<List<ResultGetAllRoutesForInsertVisitorConstantRouteDto>> GetAllRoutesForInsertVisitorPlan()
    {
        return new ResultDto<List<ResultGetAllRoutesForInsertVisitorConstantRouteDto>>();
    }
}