using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Application.Interface.BaseInfoSection.QuestionSettingTranslate.Commands.InsertQuestionSettingTranslate;
using Accounting.Domain.Entities.QuestionSetting;
using Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Forms;

namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Commands.InsertQuestionSettingTranslate;

public class InsertQuestionSettingTranslateService : IInsertQuestionSettingTranslateService
{
    private IDataBaseContext _context;

    public InsertQuestionSettingTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertQuestionSettingTranslateDto> InsertQuestionSettingTranslate(NewQuestionSettingTranslateFrm reqFrm)
    {
        clsQuestionSettingTranslate QuestionSettingTranslate = new clsQuestionSettingTranslate
        {
            QuestionSettingId = reqFrm.QuestionSettingId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.QuestionSettingTranslates.Add(QuestionSettingTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertQuestionSettingTranslateDto>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertQuestionSettingTranslateDto
            {
                QuestionSettingTranslateId = QuestionSettingTranslate.ID
            },
        };
    }
}