using Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppVersion;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Application.Setting.Queries.GetCurrentAppVersion;

public class GetCurrentAppVersionService : IGetCurrentAppVersionService
{
    private readonly IDataBaseContext _context;

    public GetCurrentAppVersionService(IDataBaseContext context)
    {
            _context = context;
        }
    public ResultDto<ResultGetCurrentAppVersionDto> GetCurrentAppVersion()
    {
            var result = new ResultDto<ResultGetCurrentAppVersionDto>();
            try
            {
                ResultGetCurrentAppVersionDto answerQuestion =
                   _context.QuestionSettings.Where(x => x.Abbreviation.ToUpper() == "APPV")
                   .Select(x => new ResultGetCurrentAppVersionDto
                   {
                       CurrentAppVersion = x.Settings.FirstOrDefault().AnswerValueText
                   }).FirstOrDefault();

                result.IsSuccess = true;
                result.Message = "true";
                result.Data = answerQuestion;
            }
            catch (Exception)
            {

                result.Message = "false ex";
                result.Data = new ResultGetCurrentAppVersionDto();
            }
            return result;
        }
}