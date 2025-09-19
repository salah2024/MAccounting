using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Application.Interface.BaseInfoSection.QuestionSettingTranslate.Commands.UpdateQuestionSettingTranslate;
using Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Forms;

namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Commands.UpdateQuestionSettingTranslate;

public class UpdateQuestionSettingTranslateService : IUpdateQuestionSettingTranslateService
{
    private IDataBaseContext _context;
    public UpdateQuestionSettingTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateQuestionSettingTranslate(UpdateQuestionSettingTranslateFrm reqFrm)
    {
        var result = _context.QuestionSettingTranslates.FirstOrDefault(c => c.ID == reqFrm.QuestionSettingTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            result.LanguageId = reqFrm.LanguageId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}