using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;

public class InsertCategoryTranslateService : IInsertCategoryTranslateService
{
    private IDataBaseContext _context;

    public InsertCategoryTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertCategoryTranslateDto> InsertCategoryTranslate(NewCategoryTranslateFrm reqFrm)
    {
        clsCategoryTranslate CategoryTranslate = new clsCategoryTranslate
        {
            CategoryId = reqFrm.CategoryId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.CategoryTranslates.Add(CategoryTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertCategoryTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertCategoryTranslateDto
            {
                CategoryTranslateId = CategoryTranslate.ID
            },
        };
    }
}