using Accounting.Application.Interface.Setting.Commands;
using Accounting.Application.Interface.Setting.Queries.GetAllAccountingHeadForQuestionSetting;
using Accounting.Application.Interface.Setting.Queries.GetAllQuestionSettingForSetting;
using Accounting.Application.Interface.Setting.Queries.GetAllSettingValues;
using Accounting.Application.Interface.Setting.Queries.GetValueTypeForGetAllQuestionSetting;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Setting;

public interface ISettingFacad
{
    IInsertNewSettingService insertNewSettingService { get; }
    IGetAllQuestionSettingForSettingService getAllQuestionSettingForSettingService { get; }
    IGetValueTypeForGetAllQuestionSettingService getValueTypeForGetAllQuestionSettingService { get; }
    IGetAllAccountingHeadForQuestionSettingService getAllAccountingHeadForQuestionSettingService { get; }
    IGetAllSettingValuesService getAllSettingValuesService { get; }
}