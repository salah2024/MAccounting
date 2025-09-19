using Accounting.Application.Dtos;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Forms;
using Accounting.Application.Services.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Securities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Twilio.Types;

namespace EndPoint.Accounting.Areas.Reports;

/// <summary>
/// حواله خروج
/// </summary>
[Route("api/[controller]/[action]")]
[ApiController]
public class OutgoingRemittanceController(
    ISellFactorFacad sellFactorFacad,
    IProductModelStockSellFactorFacad productModelStockSellFactorFacad,
    IOutgoingRemittanceFacad outgoingRemittanceFacad,
    IUserRoleFacad userRoleFacad,
    IApplicationUserManager userManager,
    IDataBaseContext context) : ControllerBase
{
    private readonly ISellFactorFacad _sellFactorFacad = sellFactorFacad;
    private readonly IProductModelStockSellFactorFacad _productModelStockSellFactorFacad = productModelStockSellFactorFacad;
    private readonly IOutgoingRemittanceFacad _outgoingRemittanceFacad = outgoingRemittanceFacad;
    private readonly IUserRoleFacad _userRoleFacad = userRoleFacad;

    /// <summary>
    /// گرفتن فاکتور های تایید شده برای حواله خروج
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<GetConfirmedFactorForOutgoingRemittanceDto>>> GetConfirmedFactors(RequestOutgoingRemittanceDto request)
    {
        var result = new ResultDto<GetConfirmedFactorForOutgoingRemittanceDto>
        {
            IsSuccess = true,
            Data = new()
        };
        var outgoingRemittance = await _sellFactorFacad.GetConfirmedFactorsForOutgoingRemittanceService.ExecuteAsync(request);
        result.Data = outgoingRemittance;
        result.ListCount = outgoingRemittance.FactorCount;
        return Ok(result);

    }

    /// <summary>
    /// گرفتن آیتم های داخل فاکتور ها
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<List<ResultSellFactorItemForOutgoingRemittanceDto>>>> GetFactorItems(RequestGetFactorItemForOutgoingRemittanceDto request)
    {
        var result = new ResultDto<List<ResultSellFactorItemForOutgoingRemittanceDto>>
        {
            Data = new()
        };

        // آیا در در داخل فاکتور ها، فاکتور تایید نشده وجود دارد
        var checkForFactorIds = await _sellFactorFacad.CheckForNotConfirmedFactorService.ExecuteAsync(request.FactorIds);
        result.IsSuccess = checkForFactorIds.IsSuccessful;
        if (!result.IsSuccess)
        {
            result.Message = $"Factor id: {checkForFactorIds.NotConfirmedFactorId} is not confirmed";
            return BadRequest(result);
        }
        // گرفتن محصولات داخل فاکتور ها
        var data = await _productModelStockSellFactorFacad.GetSellFactorItemsForOutgoingRemittanceService.ExecuteAsync(request);
        result.Data = data.Items;
        result.ListCount = data.ListCount;
        return Ok(result);
    }

    /// <summary>
    /// ایجاد حواله خروج
    /// </summary>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultInsertOutgoingRemittanceDto>>> Create(InsertOutgoingRemittanceFrm request)
    {
        var result = new ResultDto<ResultInsertOutgoingRemittanceDto>()
        {
            IsSuccess = true,
            Data = new()
        };

        // آیا راننده انتخاب شده نقش راننده دارد ؟
        if (!await _userRoleFacad.CheckUserInRoleService.ExecuteAsync(request.DriverId, ConstantKeys.DriverRoleId))
        {
            result.Message = "Selected driver doesn't have driver role";
            return Ok(result);
        }

        // آیا موزع انتخاب شده نقش موزع دارد ؟
        if (!await _userRoleFacad.CheckUserInRoleService.ExecuteAsync(request.DistributorId, ConstantKeys.DistributorRoleId))
        {
            result.Message = "Selected distributor doesn't have distributor role";
            return Ok(result);
        }

        // آیا در در داخل فاکتور ها، فاکتور تایید نشده وجود دارد
        var checkForFactorIds = await _sellFactorFacad.CheckForNotConfirmedFactorService.ExecuteAsync(request.FactorIds);
        result.IsSuccess = checkForFactorIds.IsSuccessful;

        if (!result.IsSuccess)
        {
            result.Message = $"Factor id: {checkForFactorIds.NotConfirmedFactorId} is not confirmed";
            return Ok(result);
        }

        // نتیجه ساخت حواله خروج
        result.Data = await _outgoingRemittanceFacad.InsertOutgoingRemittanceService.ExecuteAsync(request);
        result.Message = ConstantKeys.InsertDoneSuccessfully;
        return Ok(result);
    }
}