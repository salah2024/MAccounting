using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.MiddleWare.CheckUserHasPermissionToAccessCurrentFunction;

namespace EndPoint.Accounting.MiddleWare;

// You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
public class midCheckUserHasPermissionForCurrentTask
{
    private readonly RequestDelegate _next;

    public midCheckUserHasPermissionForCurrentTask(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext httpContext, IDataBaseContext context)
    {
        var GetFn = httpContext.Request.RouteValues.Values.ToArray();
        if (GetFn.Count() != 0)
        {
            var TaskName = GetFn[0].ToString();
            Guid userId = Guid.Parse("B5639495-1B5F-4A35-9C97-691ADA18FA64");
            RequestUserFunctionDto request = new RequestUserFunctionDto
            {
                FunctionName = TaskName,
                UserId = userId
            };
            CheckUserHasPermissionToAccessCurrentFunctionService checkUserHasPermissionToAccessCurrentFunction =
                new CheckUserHasPermissionToAccessCurrentFunctionService(context);
            ResultDto result = checkUserHasPermissionToAccessCurrentFunction.CheckUserHasPermissionToAccessCurrentFunction(request);
            if (result.IsSuccess)
            {
                await _next(httpContext);
            }
            else
            {
                httpContext.Response.StatusCode = 403;
            }
        }
        else
            await _next(httpContext);
    }
}

// Extension method used to add the middleware to the HTTP request pipeline.
public static class midCheckUserHasPermissionForCurrentTaskExtensions
{
    public static IApplicationBuilder UsemidCheckUserHasPermissionForCurrentTask(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<midCheckUserHasPermissionForCurrentTask>();
    }
}