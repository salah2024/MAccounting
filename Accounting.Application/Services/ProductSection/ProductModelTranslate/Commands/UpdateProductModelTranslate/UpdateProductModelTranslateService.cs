using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.UpdateProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.UpdateProductModelTranslate;

public class UpdateProductModelTranslateService: IUpdateProductModelTranslateService
{
    private IDataBaseContext _context;
    public UpdateProductModelTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateProductModelTranslate(UpdateProductModelTranslateFrm reqFrm)
    {
        var result = _context.ProductModelTranslates.FirstOrDefault(c => c.ID == reqFrm.ProductModelTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.KeyWord = reqFrm.KeyWord;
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