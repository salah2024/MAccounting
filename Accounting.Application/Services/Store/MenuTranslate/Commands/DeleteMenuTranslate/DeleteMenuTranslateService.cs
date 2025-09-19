using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.DeleteMenuTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.MenuTranslate.Commands.DeleteMenuTranslate;

public class DeleteMenuTranslateService: IDeleteMenuTranslateService
{
    private IDataBaseContext _context;

    public DeleteMenuTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteMenuTranslate(RequestDeleteMenuTranslateDto request)
    {
        var MenuTranslate = _context.MenuTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (MenuTranslate != null)
        {
            MenuTranslate.IsDeleted = true;
            MenuTranslate.RemoveDateTime = DateTime.Now;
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