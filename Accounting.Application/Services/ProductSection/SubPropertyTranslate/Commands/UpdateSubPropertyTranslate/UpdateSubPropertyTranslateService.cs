using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.UpdateSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.UpdateSubPropertyTranslate;

public class UpdateSubPropertyTranslateService: IUpdateSubPropertyTranslateService
{
    private IDataBaseContext _context;
    public UpdateSubPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateSubPropertyTranslate(UpdateSubPropertyTranslateFrm reqFrm)
    {
        var result = _context.SubPropertyTranslates.FirstOrDefault(c => c.ID == reqFrm.SubPropertyTranslateId);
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