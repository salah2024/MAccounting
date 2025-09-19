using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.UpdatePropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.UpdatePropertyTranslate;

public class UpdatePropertyTranslateService: IUpdatePropertyTranslateService
{
    private IDataBaseContext _context;
    public UpdatePropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdatePropertyTranslate(UpdatePropertyTranslateFrm reqFrm)
    {
        var result = _context.PropertyTranslates.FirstOrDefault(c => c.ID == reqFrm.PropertyTranslateId);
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