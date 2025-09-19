using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.UpdateMenuTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.ProductSection.MenuTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.MenuTranslate.Commands.UpdateMenuTranslate;

public class UpdateMenuTranslateService: IUpdateMenuTranslateService
{
    private IDataBaseContext _context;
    public UpdateMenuTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateMenuTranslate(UpdateMenuTranslateFrm reqFrm)
    {
        var result = _context.MenuTranslates.FirstOrDefault(c => c.ID == reqFrm.MenuTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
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