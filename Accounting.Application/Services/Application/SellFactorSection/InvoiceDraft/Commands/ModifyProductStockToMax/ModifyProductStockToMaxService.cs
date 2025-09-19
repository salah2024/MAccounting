using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.ModifyProductStockToMax;

public class ModifyProductStockToMaxService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IModifyProductStockToMaxService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultDto<ResultModifyProductStockToMaxDto>> ExecuteAsync(RequestModifyProductStockToMaxDto request)
    {
        var result = new ResultDto<ResultModifyProductStockToMaxDto>();

        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();

        var productModel = await _context.InvoiceDraftProducts
            .Where(x => !x.InvoiceDraft.IsConfirm)
            .Where(x => x.ProductModelId == request.ProductModelId)
            .FirstOrDefaultAsync(x => x.InvoiceDraft.UserId == userId);

        if (productModel is null)
        {
            result.Message = "Product not found in invoice draft!";
            return result;
        }

        result.IsSuccess = true;
        return result;
    }
}