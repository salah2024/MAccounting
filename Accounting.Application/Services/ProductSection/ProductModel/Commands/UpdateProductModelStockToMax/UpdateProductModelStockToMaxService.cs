using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.UpdateProductModelStockToMax;

public class UpdateProductModelStockToMaxService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IUpdateProductModelStockToMaxService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    public async Task<ResultDto<ResultUpdateProductModelStockToMaxDto>> ExecuteAsync(Guid productModelId)
    {
        var result = new ResultDto<ResultUpdateProductModelStockToMaxDto>()
        {
            Data = new()
        };
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var productModel = await _context.InvoiceDraftProducts
            .Where(x => !x.InvoiceDraft.IsConfirm)
            .Where(x => x.InvoiceDraft.UserId == userId)
            .FirstOrDefaultAsync(x => x.ProductModelId == productModelId);
        if (productModel is null)
        {
            return result;
        }
        productModel.Count = productModel.Count = productModel.ProductModel.StockQuantity;
        await _context.SaveChangesAsync();
        result.IsSuccess = true;
        return result;
    }
}