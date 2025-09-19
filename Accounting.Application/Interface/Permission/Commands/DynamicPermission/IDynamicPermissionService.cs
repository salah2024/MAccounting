using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Accounting.Application.Interface.Permission.Commands.DynamicPermission;

public interface IDynamicPermissionService
{
    ResultDto DynamicPermission(AuthorizationFilterContext context);
}