namespace Accounting.Application.Services.Setting.Queries.GetAllSettingValues;

public class ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto
{
    public List<ResultGetAllSettingValuesBoolDto> lstSettingValuesBool { get; set; }
    public List<ResultGetAllSettingValuesSelectDto> lstSettingValuesSelect { get; set; }
    public List<ResultGetAllSettingValuesNumberDto> lstSettingValuesNumber { get; set; }
    public List<ResultGetAllSettingValuesTextDto> lstSettingValuesText { get; set; }
    public List<ResultGetAllAccountingHeadDefaultForRecieptsDto> lstAccountingHeadDefaultForReciepts { get; set; }
}