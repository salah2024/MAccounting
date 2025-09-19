using Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.QuestionSettingTranslate.Commands.UpdateQuestionSettingTranslate;

public interface IUpdateQuestionSettingTranslateService
{
    ResultDto UpdateQuestionSettingTranslate(UpdateQuestionSettingTranslateFrm reqFrm);
}