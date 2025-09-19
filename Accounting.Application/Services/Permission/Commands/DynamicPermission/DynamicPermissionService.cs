using Accounting.Application.Interface.Permission.Commands.DynamicPermission;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Accounting.Application.Services.Permission.Commands.DynamicPermission;

public class DynamicPermissionService: IDynamicPermissionService
{
    private IDataBaseContext _context;

    public DynamicPermissionService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DynamicPermission(AuthorizationFilterContext context)
    {

        //var actionName1 = context.HttpContext.Request.RouteValues.Values.ToList();
        //var actionName = context.HttpContext.Request.RouteValues.Values.ToList()[0].ToString();

        var actionName = context.ActionDescriptor.RouteValues["action"];

        var userId = context.HttpContext.User.FindFirst("UserId").Value;

        var roleUsers = _context.UserInRoles.Where(u => u.UserId == Guid.Parse(userId)).Select(v => v.RoleId).ToList();
            
        var roleAction = _context.RoleClaimJwts.Where(r => r.ClaimValue == actionName).Select(v => v.RoleId).ToList();

        var res = roleUsers.Any(p => roleAction.Contains(p));
        if (res)
        {
            return new ResultDto()
            {
                IsSuccess = true,
                Message = ""
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ""
            };
        }
    }
}