using Accounting.Application.Services.Setting.Queries.GetAllAccountingHeadForQuestionSetting;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Setting.Queries.GetAllAccountingHeadForQuestionSetting;

public interface IGetAllAccountingHeadForQuestionSettingService
{
    ResultDto<List<ResultGetAllAccountingHeadForQuestionSettingDto>> GetAllAccountingHeadForQuestionSetting();
}