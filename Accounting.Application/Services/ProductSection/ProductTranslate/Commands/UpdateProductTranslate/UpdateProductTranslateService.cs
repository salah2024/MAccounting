using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.UpdateProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductTranslate.Commands.UpdateProductTranslate;

public class UpdateProductTranslateService: IUpdateProductTranslateService
{
    private IDataBaseContext _context;
    public UpdateProductTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateProductTranslate(UpdateProductTranslateFrm reqFrm)
    {
        var result = _context.ProductTranslates.FirstOrDefault(c => c.ID == reqFrm.ProductTranslateId);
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