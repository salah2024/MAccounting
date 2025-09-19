using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EndPoint.Accounting.Filters;

/// <summary>
/// بررسی وجود سال مالی فعال
/// </summary>
public class CheckFinancialYearAttribute : ActionFilterAttribute
{
    private readonly IDateTimeService _dateTimeService;

    public CheckFinancialYearAttribute(IDateTimeService dateTimeService)
    {
        _dateTimeService = dateTimeService;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var currentFinancialYear = ConstantKeys.CurrentFinancialYear;
        var now = _dateTimeService.GetDateTimeNow();

        if (currentFinancialYear is { IsOpen: false } || now > currentFinancialYear.ToDate || now < currentFinancialYear.FromDate)
        {
            context.Result = new BadRequestObjectResult(-100);
        }
        else
        {
            await next();
        }
    }
}