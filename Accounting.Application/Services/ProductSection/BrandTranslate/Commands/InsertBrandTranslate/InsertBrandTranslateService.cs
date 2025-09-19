using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;

public class InsertBrandTranslateService : IInsertBrandTranslateService
{
    private IDataBaseContext _context;

    public InsertBrandTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertBrandTranslateDto> InsertBrandTranslate(NewBrandTranslateFrm reqFrm)
    {
        clsBrandTranslate BrandTranslate = new clsBrandTranslate
        {
            BrandId = reqFrm.BrandId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.BrandTranslates.Add(BrandTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertBrandTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertBrandTranslateDto
            {
                BrandTranslateId = BrandTranslate.ID
            },
        };
    }
}