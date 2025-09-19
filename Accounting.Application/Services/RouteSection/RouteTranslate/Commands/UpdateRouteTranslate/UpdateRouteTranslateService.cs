using Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.UpdateRouteTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.RouteTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.RouteTranslate.Commands.UpdateRouteTranslate;

public class UpdateRouteTranslateService: IUpdateRouteTranslateService
{
    private IDataBaseContext _context;

    public UpdateRouteTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateRouteTranslate(UpdateRouteTranslateFrm reqFrm)
    {
        var result = _context.RouteTranslates.FirstOrDefault(t => t.ID == reqFrm.RouteTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            result.LanguageId = reqFrm.LanguageId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}