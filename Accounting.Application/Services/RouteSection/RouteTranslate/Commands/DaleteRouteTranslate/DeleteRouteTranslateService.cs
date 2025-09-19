using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;

public class DeleteRouteTranslateService : IDeleteRouteTranslateService
{
    private IDataBaseContext _context;

    public DeleteRouteTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteRouteTranslate(RequestDeleteRouteTranslateDto reqFrm)
    {
        var routeTranslate = _context.RouteTranslates.FirstOrDefault(g => g.ID == reqFrm.Id);
        if (routeTranslate != null)
        {
            routeTranslate.IsDeleted = true;
            routeTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}