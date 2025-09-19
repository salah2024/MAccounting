using Accounting.Application.Services.Setting.Queries.GetAllSettingValues;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Setting.Queries.GetAllSettingValues;

public interface IGetAllSettingValuesService
{
    ResultDto<ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto> GetAllSettingValues();
}