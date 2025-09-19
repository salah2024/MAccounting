using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.Circular.Commands.ActiveDeactiveCircular;
using Accounting.Application.Services.DistributeSection.Circular.Forms;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Distribute;

/// <summary>
/// کنترلر بخشنامه
/// </summary>
[Route("api/[controller]/[action]")]
[ApiController]
public class CircularController : ControllerBase
{
    private readonly ICircularFacade _circularFacade;

    public CircularController(ICircularFacade circularFacade)
    {
        _circularFacade = circularFacade;
    }

    [HttpPost]
    public async Task<IActionResult> Create(InsertCircularFrm request)
    {
        var result = await _circularFacade.InsertCircularService.ExecuteAsync(request);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> GetAllCircular(RequestGetAllCircularDto request)
    {
        var result = await _circularFacade.GetAllCircularService.GetAllCircular(request);
        return Ok(result);
    }


    [HttpPost]
    public async Task<IActionResult> GetCircularWithId(RequestGetCircularWithIdDto request)
    {
        var result = await _circularFacade.GetCircularWithIdService.GetCircularWithId(request);
        return Ok(result);
    }


    [HttpPost]
    public async Task<IActionResult> ActiveDeactiveCircular(RequestActiveDeactiveCircularDto request)
    {
        var result = await _circularFacade.ActiveDeactiveCircularService.ActiveDeactiveCircular(request);
        return Ok(result);
    }
}