using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.InsertBaseInfoTypeTranslate;
using Accounting.Domain.Entities.BaseInfo;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.InsertBaseInfoTypeTranslate;

public class InsertBaseInfoTypeTranslateService : IInsertBaseInfoTypeTranslateService
{
    private IDataBaseContext _context;

    public InsertBaseInfoTypeTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertBaseInfoTypeTranslateDto> InsertBaseInfoTypeTranslate(NewBaseInfoTypeTranslateFrm reqFrm)
    {
        clsBaseInfoTypeTranslate BaseInfoTypeTranslate = new clsBaseInfoTypeTranslate
        {
            BaseInfoTypeId = reqFrm.BaseInfoTypeId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.BaseInfoTypeTranslates.Add(BaseInfoTypeTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertBaseInfoTypeTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertBaseInfoTypeTranslateDto
            {
                BaseInfoTypeTranslateId = BaseInfoTypeTranslate.ID
            },
        };
    }
}