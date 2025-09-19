using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.InsertProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.ProductTranslate.Commands.InsertProductTranslate;

public class InsertProductTranslateService : IInsertProductTranslateService
{
    private IDataBaseContext _context;

    public InsertProductTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertProductTranslateDto> InsertProductTranslate(NewProductTranslateFrm reqFrm)
    {
        clsProductTranslate ProductTranslate = new clsProductTranslate
        {
            ProductId = reqFrm.ProductId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.ProductTranslates.Add(ProductTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertProductTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertProductTranslateDto
            {
                ProductTranslateId = ProductTranslate.ID
            },
        };
    }
}