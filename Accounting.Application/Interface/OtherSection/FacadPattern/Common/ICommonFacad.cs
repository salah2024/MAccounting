using Accounting.Application.Interface.Common.GetAllOffType;
using Accounting.Application.Interface.Common.GetAllRoles;
using Accounting.Application.Interface.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;
using Accounting.Application.Interface.Common.GetProfitRatePercentageDefault;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Common;

public interface ICommonFacad
{
    IGetAllUserGroupSelectedInAccountingHeadUserGroupService getAllUserGroupSelectedInAccountingHeadUserGroupService { get; }
    IGetProfitRatePercentageDefaultService getProfitRatePercentageDefaultService { get; }
    IGetAllOffTypeService getAllOffTypeService { get; }
    IGetAllRolesCommonService getAllRolesCommonService { get; }
}
