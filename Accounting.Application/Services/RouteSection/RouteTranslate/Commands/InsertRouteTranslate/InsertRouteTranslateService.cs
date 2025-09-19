using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.RouteTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Application.Services.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;

public class InsertRouteTranslateService: IInsertRouteTranslateService
{
    private IDataBaseContext _context;

    public InsertRouteTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertRouteTranslateDto> InsertRouteTranslate(NewRouteTranslateFrm reqFrm)
    {
        clsRouteTranslate routeTranslate = new clsRouteTranslate()
        {
            RouteId = reqFrm.RouteId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId
        };
        _context.RouteTranslates.Add(routeTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertRouteTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertRouteTranslateDto()
            {
                RouteTranslateId = routeTranslate.ID
            }
        };

    }
}