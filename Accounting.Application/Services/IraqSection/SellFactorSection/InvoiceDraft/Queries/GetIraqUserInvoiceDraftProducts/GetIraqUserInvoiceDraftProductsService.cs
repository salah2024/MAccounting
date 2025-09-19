using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.IraqSection.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.SellFactorSection.InvoiceDraft.Queries.GetIraqUserInvoiceDraftProducts;

public class GetIraqUserInvoiceDraftProductsService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor)
    : IGetIraqUserInvoiceDraftProductsService
{
    public async Task<ResultDto<ResultGetIraqUserInvoiceDraftProductsDto>> ExecuteAsync(RequestGetIraqUserInvoiceDraftProductsDto request)
    {
        var result = new ResultDto<ResultGetIraqUserInvoiceDraftProductsDto>
        {
            IsSuccess = true,
            Data = new()
        };
        var userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

        result.Data.Products = await context.InvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.UserId == userId)
            .SelectMany(x => x.Products)
            .Select(x => new ProductInGetIraqUserInvoiceDraftProductsDto
            {
                Id = x.ProductModelId,
                Image = x.ProductModel.ProductModelMedias.OrderBy(pm => pm.Order).First().Media.FileName,
                Title = x.ProductModel.Product.ProductTranslates.Where(pt=> pt.LanguageId == request.LanguageId)
                    .Select(pt=> pt.Name)
                    .FirstOrDefault() ?? x.ProductModel.Product.Name + " " +
                    x.ProductModel.ProductModelTranslates.Where(pmt => pmt.LanguageId == request.LanguageId)
                        .Select(pmt => pmt.Name)
                        .FirstOrDefault() ?? x.ProductModel.Name,
                BrandImage = x.ProductModel.Product.Brand!.BrandMedias.OrderBy(bm => bm.Order).First().Media.FileName,
                CategoryTitle = x.ProductModel.Product.Category.CategoryTranslates.Where(ct => ct.LanguageId == request.LanguageId)
                    .Select(ct=>ct.Name)
                    .FirstOrDefault() ?? x.ProductModel.Product.Name,
                Price = x.ProductModel.ProductModelStocks.First().MainSellPrice,
                CountInInvoiceDraft = x.Count,
                ProductStock = x.ProductModel.ProductModelStocks.Sum(pms => pms.StockCount)
            })
            .ToListAsync();

        return result;
    }
}