using Accounting.Application.Interface.BaseInfoSection.QuestionSettingTranslate.Queries.GetAllQuestionSettingTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Queries.GetAllQuestionSettingTranslate;

public class GetAllQuestionSettingTranslateService : IGetAllQuestionSettingTranslateService
{
    private IDataBaseContext _context;

    public GetAllQuestionSettingTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllQuestionSettingTranslateDto>> GetAllQuestionSettingTranslate(RequestGetAllQuestionSettingTranslateDto Request)
    {
        List<ResultGetAllQuestionSettingTranslateDto> lstPMT =
            _context.QuestionSettingTranslates.Where(x => x.QuestionSettingId == Request.QuestionSettingId)
                .Select(PMT => new ResultGetAllQuestionSettingTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName = PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllQuestionSettingTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}