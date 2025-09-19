using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.UpdateBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.BrandTranslate.Commands.UpdateBrandTranslate;

public class UpdateBrandTranslateService: IUpdateBrandTranslateService
{
    private IDataBaseContext _context;
    public UpdateBrandTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateBrandTranslate(UpdateBrandTranslateFrm reqFrm)
    {
        var result = _context.BrandTranslates.FirstOrDefault(c => c.ID == reqFrm.BrandTranslateId);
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