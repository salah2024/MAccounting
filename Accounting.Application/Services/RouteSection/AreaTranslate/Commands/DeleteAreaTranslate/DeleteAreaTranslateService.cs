using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;

public class DeleteAreaTranslateService: IDeleteAreaTranslateService
{
    private IDataBaseContext _context;

    public DeleteAreaTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteAreaTranslate(RequestDeleteAreaTranslateDto reqFrm)
    {
        var areaTranslate = _context.AreaTranslates.FirstOrDefault(g => g.ID == reqFrm.Id);
        if (areaTranslate != null)
        {
            areaTranslate.IsDeleted = true;
            areaTranslate.RemoveDateTime = DateTime.Now;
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