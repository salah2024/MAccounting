using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Setting.Queries.GetAllQuestionSettingForSetting;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Setting.Queries.GetAllQuestionSetting;

public class GetAllQuestionSettingForSettingService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IGetAllQuestionSettingForSettingService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
    public ResultDto<List<ResultGetAllQuestionSettingForSettingDto>> GetAllQuestionSettingForSetting()
    {
        List<ResultGetAllQuestionSettingForSettingDto> QuestionSetting = _context.QuestionSettings
            .Select(p => new ResultGetAllQuestionSettingForSettingDto()
            {
                Id = p.ID,
                Question = p.QuestionSettingTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                    p.QuestionSettingTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Name : p.Question,
                ObjectShowTypeName = p.ObjectShowTypeName,
                lstAnswers = _context.BaseInfos.Where(x => x.BaseInfoType.Name.ToLower() == p.CorrespondingInBaseInfoType.ToLower())
                    .Select(item => new AnswersGetAllQuestionSettingForSettingDto
                    {
                        Id = item.ID,
                        Answer = item.Name,
                        Order = item.Order
                    }).OrderBy(x => x.Order).ToList(),
                Order = p.Order
            }).OrderBy(x => x.Order).ToList();
        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllQuestionSettingForSettingDto>>()
        {
            Data = QuestionSetting,
            IsSuccess = true,
            Message = strMessage,
            ListCount = QuestionSetting.Count
        };
    }
}