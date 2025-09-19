using Accounting.Application.Services.Setting.Queries.GetValueTypeForGetAllQuestionSetting;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Setting.Queries.GetValueTypeForGetAllQuestionSetting;

public interface IGetValueTypeForGetAllQuestionSettingService
{
    ResultDto<List<ResultValueTypeGetAllQuestionSettingForSettingDto>> GetValueTypeForGetAllQuestionSetting();
}