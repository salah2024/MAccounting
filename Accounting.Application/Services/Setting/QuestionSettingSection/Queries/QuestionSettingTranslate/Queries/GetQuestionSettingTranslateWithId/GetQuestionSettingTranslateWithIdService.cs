using Accounting.Application.Interface.BaseInfoSection.QuestionSettingTranslate.Queries.GetQuestionSettingTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Queries.GetQuestionSettingTranslateWithId;

public class GetQuestionSettingTranslateWithIdService : IGetQuestionSettingTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetQuestionSettingTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetQuestionSettingTranslateWithIdDto> GetQuestionSettingTranslateWithId(RequestGetQuestionSettingTranslateWithIdDto Request)
    {
        ResultGetQuestionSettingTranslateWithIdDto ResultPMT = _context.QuestionSettingTranslates.Where(x => x.ID == Request.QuestionSettingTranslateId)
            .Select(PMT => new ResultGetQuestionSettingTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId = PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetQuestionSettingTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}