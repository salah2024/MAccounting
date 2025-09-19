using Accounting.Application.Interface.OtherSection.FacadPattern.Permission;
using Accounting.Application.Services.Permission.Commands.DynamicPermission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Accounting.Application.Attribute;

public class PermissionDynamic : AuthorizeAttribute, IAuthorizationFilter

{
    public void OnAuthorization(AuthorizationFilterContext context)
    {


        var _dynamicPermissionFacad = (IDynamicPermissionFacad)context.HttpContext
            .RequestServices
            .GetService(typeof(IDynamicPermissionFacad));
        var hasAllowAnonymous =
            context.
                ActionDescriptor.
                EndpointMetadata.
                Any(e => e.GetType() ==
                         typeof(AllowAnonymousAttribute));

        var hasAllowAnonymousa = context.ActionDescriptor.RouteValues["action"];


        if (!hasAllowAnonymous)
        {
            if (context.HttpContext.User.Identity.IsAuthenticated)
            {
                var result = _dynamicPermissionFacad.dynamicPermissionService.DynamicPermission(context);
                if (!result.IsSuccess)
                {
                    context.Result = new UnauthorizedResultDto();
                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}