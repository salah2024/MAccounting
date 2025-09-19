using Accounting.Application.Interface.Common.GetAllOffType;
using Accounting.Application.Interface.Common.GetAllRoles;
using Accounting.Application.Interface.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;
using Accounting.Application.Interface.Common.GetProfitRatePercentageDefault;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Common;
using Accounting.Application.Services.Common.GetAllOffType;
using Accounting.Application.Services.Common.GetAllRolesCommon;
using Accounting.Application.Services.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;
using Accounting.Application.Services.Common.GetProfitRatePercentageDefault;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Common;

public class CommonFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : ICommonFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    private IGetAllUserGroupSelectedInAccountingHeadUserGroupService _getAllUserGroupSelectedInAccountingHeadUserGroupService;
    public IGetAllUserGroupSelectedInAccountingHeadUserGroupService getAllUserGroupSelectedInAccountingHeadUserGroupService
    {
        get
        {
            return _getAllUserGroupSelectedInAccountingHeadUserGroupService = _getAllUserGroupSelectedInAccountingHeadUserGroupService ?? new GetAllUserGroupSelectedInAccountingHeadUserGroupService(_context);
        }
    }

    private IGetProfitRatePercentageDefaultService _getProfitRatePercentageDefaultService;
    public IGetProfitRatePercentageDefaultService getProfitRatePercentageDefaultService
    {
        get
        {
            return _getProfitRatePercentageDefaultService = _getProfitRatePercentageDefaultService ?? new GetProfitRatePercentageDefaultService(_context);
        }
    }

    private IGetAllOffTypeService _getAllOffTypeService;
    public IGetAllOffTypeService getAllOffTypeService
    {
        get
        {
            return _getAllOffTypeService = _getAllOffTypeService ?? new GetAllOffTypeService(_context, _httpContextAccessor);
        }
    }

    private IGetAllRolesCommonService _getAllRolesCommonService;
    public IGetAllRolesCommonService getAllRolesCommonService
    {
        get
        {
            return _getAllRolesCommonService = _getAllRolesCommonService ?? new GetAllRolesCommonService(_context, _httpContextAccessor);
        }
    }
}
