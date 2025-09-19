using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetInvoiceProducts;

public class GetInvoiceProductsService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IGetInvoiceProductsService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultDto<List<ResultGetInvoiceProductsDto>>> ExecuteAsync(RequestGetInvoiceProductsDto request)
    {
        var result = new ResultDto<List<ResultGetInvoiceProductsDto>>();
        var invoiceDraft = await _context.InvoiceDrafts
            .Where(x => x.IsConfirm)
            .Include(x => x.Products)
            .ThenInclude(x => x.ProductModel)
            .FirstOrDefaultAsync(x => x.ID == request.InvoiceDraftId);
        if (invoiceDraft is null)
        {
            return result;
        }

        result.Data = new List<ResultGetInvoiceProductsDto>();
        foreach (var product in invoiceDraft.Products)
        {
            result.Data.Add(new ResultGetInvoiceProductsDto
            {
                Count = product.Count,
                ProductPrice = product.ProductModel.SellPrice!.Value,
                ProductTitle = product.ProductModel.JpProductTitle!
            });
        }

        if (!invoiceDraft.IsPrinted)
        {
            invoiceDraft.IsPrinted = true;
            await _context.SaveChangesAsync();
        }
        result.IsSuccess = true;
        return result;
    }
}