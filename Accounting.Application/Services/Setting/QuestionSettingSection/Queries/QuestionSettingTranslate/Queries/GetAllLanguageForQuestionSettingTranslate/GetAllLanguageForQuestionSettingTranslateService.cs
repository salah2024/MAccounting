using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.QuestionSettingTranslate.Queries.GetAllLanguageForQuestionSettingTranslate;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Setting.QuestionSettingSection.Queries.QuestionSettingTranslate.Queries.GetAllLanguageForQuestionSettingTranslate;



public class GetAllLanguageForQuestionSettingTranslateService : IGetAllLanguageForQuestionSettingTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForQuestionSettingTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForQuestionSettingTranslateDto>> GetAllLanguageForQuestionSettingTranslate()
    {
        List<ResultGetAllLanguageForQuestionSettingTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForQuestionSettingTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForQuestionSettingTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}