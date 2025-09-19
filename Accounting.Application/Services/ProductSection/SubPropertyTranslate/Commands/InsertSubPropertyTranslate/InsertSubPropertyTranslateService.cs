using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.PropertySubProperty;

namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;

public class InsertSubPropertyTranslateService : IInsertSubPropertyTranslateService
{
    private IDataBaseContext _context;

    public InsertSubPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertSubPropertyTranslateDto> InsertSubPropertyTranslate(NewSubPropertyTranslateFrm reqFrm)
    {
        clsSubPropertyTranslate SubPropertyTranslate = new clsSubPropertyTranslate
        {
            SubPropertyId = reqFrm.SubPropertyId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.SubPropertyTranslates.Add(SubPropertyTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertSubPropertyTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertSubPropertyTranslateDto
            {
                SubPropertyTranslateId = SubPropertyTranslate.ID
            },
        };
    }
}