using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.UpdateAreaTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.AreaTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.AreaTranslate.Commands.UpdateAreaTranslate;

public class UpdateAreaTranslateService: IUpdateAreaTranslateService
{
    private IDataBaseContext _context;

    public UpdateAreaTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateAreaTranslate(UpdateAreaTranslateFrm reqFrm)
    {
        var result = _context.AreaTranslates.FirstOrDefault(t => t.ID == reqFrm.AreaTranslateId);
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