using Accounting.Application.Interface.BaseInfoSection.QuestionSettingTranslate.Commands.DeleteQuestionSettingTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Commands.DeleteQuestionSettingTranslate;

public class DeleteQuestionSettingTranslateService : IDeleteQuestionSettingTranslateService
{
    private IDataBaseContext _context;

    public DeleteQuestionSettingTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteQuestionSettingTranslate(RequestDeleteQuestionSettingTranslateDto request)
    {
        var QuestionSettingTranslate = _context.QuestionSettingTranslates.FirstOrDefault(c => c.ID == request.Id);
        if (QuestionSettingTranslate != null)
        {
            QuestionSettingTranslate.IsDeleted = true;
            QuestionSettingTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}