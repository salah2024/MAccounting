using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.PropertySubProperty;

namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;

public class InsertPropertyTranslateService : IInsertPropertyTranslateService
{
    private IDataBaseContext _context;

    public InsertPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertPropertyTranslateDto> InsertPropertyTranslate(NewPropertyTranslateFrm reqFrm)
    {
        clsPropertyTranslate PropertyTranslate = new clsPropertyTranslate
        {
            PropertyId = reqFrm.PropertyId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.PropertyTranslates.Add(PropertyTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertPropertyTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertPropertyTranslateDto
            {
                PropertyTranslateId = PropertyTranslate.ID
            },
        };
    }
}