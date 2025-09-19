using Accounting.Application.Interface.Permission.Commands.DynamicPermission;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Permission;

public interface IDynamicPermissionFacad
{
    IDynamicPermissionService dynamicPermissionService { get; }
}