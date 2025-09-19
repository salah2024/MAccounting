using Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppAccessible;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Application.Setting.Queries.GetCurrentAppAccessible;

public class GetCurrentAppAccessibleService: IGetCurrentAppAccessibleService
{
    private readonly IDataBaseContext _context;

    public GetCurrentAppAccessibleService(IDataBaseContext context)
    {
            _context = context;
        }


    public ResultDto<ResultGetCurrentAppAccessibleDto> GetCurrentAppAccessibleDto()
    {
            var result = new ResultDto<ResultGetCurrentAppAccessibleDto>();
            try
            {
                ResultGetCurrentAppAccessibleDto answerQuestion =
                    _context.QuestionSettings.Where(x => x.Abbreviation.ToUpper() == "AppAccess")
                        .Select(x => new ResultGetCurrentAppAccessibleDto
                        {
                            IsAccess = x.Settings.FirstOrDefault().AnswerBool.Value
                        }).FirstOrDefault();

                result.IsSuccess = true;
                result.Message = "true";
                result.Data = answerQuestion;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            return result;
        }
}