using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;

public class DeleteCategoryTranslateService: IDeleteCategoryTranslateService
{
    private IDataBaseContext _context;

    public DeleteCategoryTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteCategoryTranslate(RequestDeleteCategoryTranslateDto request)
    {
        var CategoryTranslate = _context.CategoryTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (CategoryTranslate != null)
        {
            CategoryTranslate.IsDeleted = true;
            CategoryTranslate.RemoveDateTime = DateTime.Now;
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