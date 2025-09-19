using Accounting.Application.Services.Setting.Queries.GetAllQuestionSetting;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Setting.Queries.GetAllQuestionSettingForSetting;

public interface IGetAllQuestionSettingForSettingService
{
    ResultDto<List<ResultGetAllQuestionSettingForSettingDto>> GetAllQuestionSettingForSetting();
}