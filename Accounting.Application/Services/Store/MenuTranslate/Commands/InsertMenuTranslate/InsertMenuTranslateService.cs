using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.InsertMenuTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.ProductSection.MenuTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Store.Menu;

namespace Accounting.Application.Services.ProductSection.MenuTranslate.Commands.InsertMenuTranslate;

public class InsertMenuTranslateService : IInsertMenuTranslateService
{
    private IDataBaseContext _context;

    public InsertMenuTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertMenuTranslateDto> InsertMenuTranslate(NewMenuTranslateFrm reqFrm)
    {
        clsMenuTranslate MenuTranslate = new clsMenuTranslate
        {
            MenuId = reqFrm.MenuId,
            Name = reqFrm.Name,
            LanguageId = reqFrm.LanguageId,
        };
        _context.MenuTranslates.Add(MenuTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertMenuTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertMenuTranslateDto
            {
                MenuTranslateId = MenuTranslate.ID
            },
        };
    }
}