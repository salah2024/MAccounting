using Accounting.Application.Services.Setting.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Setting.Commands;

public interface IInsertNewSettingService
{
    ResultDto InsertNewSetting(List<NewSettingFrm> lstReqFrm);
}