using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;
using Accounting.Domain.Entities.BaseInfo;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;

public class InsertBaseInfoTranslateService : IInsertBaseInfoTranslateService
{
    private IDataBaseContext _context;

    public InsertBaseInfoTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertBaseInfoTranslateDto> InsertBaseInfoTranslate(NewBaseInfoTranslateFrm reqFrm)
    {
        clsBaseInfoTranslate BaseInfoTranslate = new clsBaseInfoTranslate
        {
            BaseInfoId = reqFrm.BaseInfoId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.BaseInfoTranslates.Add(BaseInfoTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertBaseInfoTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertBaseInfoTranslateDto
            {
                BaseInfoTranslateId = BaseInfoTranslate.ID
            },
        };
    }
}