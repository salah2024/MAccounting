using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Accounting.Application.Dtos;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Common.IdentityToolkit;
using Microsoft.EntityFrameworkCore;

namespace EndPoint.Accounting.Areas.Reports;

/// <summary>
/// کنترلر فاکتور
/// </summary>
/// <param name="sellFactorFacad"></param>
[Route("api/[controller]/[action]")]
[ApiController]
public class FactorController(
    ISellFactorFacad sellFactorFacad,
    IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    private readonly ISellFactorFacad _sellFactorFacad = sellFactorFacad;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    /// <summary>
    /// فروش روزانه ویزیتور
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<ResultDto<GetDataForVisitorDailySalesDto>>> VisitorDailySales([FromQuery] RequestGetVisitorDailySalesDto request)
    {
        var result = new ResultDto<GetDataForVisitorDailySalesDto>
        {
            IsSuccess = true,
            Data = new()
        };
        var visitorDailySales = await _sellFactorFacad.GetVisitorDailySalesService.ExecuteAsync(request);
        result.Data = visitorDailySales;
        result.Data.CurrentUserFullName = _httpContextAccessor.HttpContext.GetUserFullNameFromToken();
        result.ListCount = visitorDailySales.FactorCount;
        return Ok(result);
    }

    [HttpGet]
    public ActionResult Details(Guid factorId)
    {
        return Ok();
    }
}