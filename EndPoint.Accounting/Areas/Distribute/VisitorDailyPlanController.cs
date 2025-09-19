using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Commands.InsertVisitorDailyPlan;
using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Forms;
using Accounting.Application.Services.DistributeSection.VisitorDailyPlan.Queries;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Distribute;

[Route("api/[controller]/[action]")]
[ApiController]
public class VisitorDailyPlanController : ControllerBase
{
    private readonly IVisitorDailyPlanFacade _visitorDailyPlanFacade;
    private readonly IDateTimeService _dateTimeService;

    public VisitorDailyPlanController(
        IVisitorDailyPlanFacade visitorDailyPlanFacade,
        IDateTimeService dateTimeService)
    {
        _visitorDailyPlanFacade = visitorDailyPlanFacade;
        _dateTimeService = dateTimeService;
    }

    /// <summary>
    /// ایجاد برنامه روزانه ویزیتور
    /// </summary>
    /// <param name="reqFrm"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultInsertVisitorDailyPlanDto>>> Create(CreateVisitorDailyPlanFrm reqFrm)
    {
        var result = await _visitorDailyPlanFacade.InsertVisitorDailyPlanService.ExecuteAsync(reqFrm);
        return Ok(result);
    }

    /// <summary>
    /// دیتا برای ایجاد برنامه روزانه ویزیتور
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public ActionResult<ResultDto<GetDataForCreateVisitorDailyPlanDto>> GetDataForCreate()
    {
        var model = new GetDataForCreateVisitorDailyPlanDto
        {
            MonthDaysCount = _dateTimeService.GetCurrentMonthDays(),
            CurrentMonthNumber = _dateTimeService.GetCurrentMonthNumber(),
            StartDayOfMonth = _dateTimeService.StartDayOfMonth()
        };
        return Ok(model);
    }
}