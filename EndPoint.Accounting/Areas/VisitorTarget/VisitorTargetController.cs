using Accounting.Application.Interface.OtherSection.FacadPattern.VisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.VisitorTarget;

/// <summary>
/// کنترلر تارگت ویزیتور
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class VisitorTargetController : ControllerBase
{
    private readonly IVisitorTargetFacade _visitorTargetFacade;

    public VisitorTargetController(IVisitorTargetFacade visitorTargetFacade)
    {
        _visitorTargetFacade = visitorTargetFacade;
    }

    /// <summary>
    /// ایجاد تارگت ویزیتور
    /// </summary>
    /// <param name="reqFrm"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Create(CreateVisitorTargetFrm reqFrm)
    {
        var result = await _visitorTargetFacade.CreateVisitorTargetService.ExecuteAsync(reqFrm);
        return Ok(result);
    }

    /// <summary>
    /// ویرایش تارگت ویزیتور
    /// </summary>
    /// <param name="reqFrm"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> Update(UpdateVisitorTargetFrm reqFrm)
    {
        var result = await _visitorTargetFacade.UpdateVisitorTargetService.ExecuteAsync(reqFrm);
        return Ok(result);
    }

    /// <summary>
    /// حذف تارگت ویزیتور
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _visitorTargetFacade.DeleteVisitorTargetService.ExecuteAsync(id);
        return Ok(result);
    }
}