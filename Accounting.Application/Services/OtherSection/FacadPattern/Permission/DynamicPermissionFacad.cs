using Accounting.Application.Interface.OtherSection.FacadPattern.Permission;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Permission.Commands.DynamicPermission;
using Accounting.Application.Services.Permission.Commands.DynamicPermission;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Permission;

public class DynamicPermissionFacad: IDynamicPermissionFacad
{
    private IDataBaseContext _context;

    public DynamicPermissionFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IDynamicPermissionService _dynamicPermissionService;

    public IDynamicPermissionService dynamicPermissionService
    {
        get
        {
            return _dynamicPermissionService = _dynamicPermissionService ?? new DynamicPermissionService(_context);
        }
    }
}