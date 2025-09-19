using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.InsertProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.InsertProductModelTranslate;

public class InsertProductModelTranslateService : IInsertProductModelTranslateService
{
    private IDataBaseContext _context;

    public InsertProductModelTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertProductModelTranslateDto> InsertProductModelTranslate(NewProductModelTranslateFrm reqFrm)
    {
        clsProductModelTranslate productModelTranslate = new clsProductModelTranslate
        {
            ProductModelId = reqFrm.ProductModelId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            KeyWord = reqFrm.KeyWord,
            LanguageId = reqFrm.LanguageId,
        };
        _context.ProductModelTranslates.Add(productModelTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertProductModelTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertProductModelTranslateDto
            {
                ProductModelTranslateId = productModelTranslate.ID
            },
        };
    }
}