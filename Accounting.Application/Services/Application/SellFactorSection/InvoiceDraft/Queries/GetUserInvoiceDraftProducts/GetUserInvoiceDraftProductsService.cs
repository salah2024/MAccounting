using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Svg.ExCSS;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftProducts;

public class GetUserInvoiceDraftProductsService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor)
    : IGetUserInvoiceDraftProductsService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultDto<ResultGetUserInvoiceDraftProductsDto>> ExecuteAsync()
    {
        var result = new ResultDto<ResultGetUserInvoiceDraftProductsDto>
        {
            IsSuccess = true,
            Data = new()
        };
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();

        result.Data.Products = await context.InvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.UserId == userId)
            .SelectMany(x => x.Products)
            .Select(x => new ProductInGetUserInvoiceDraftProductsDto
            {
                Id = x.ProductModelId,
                Image = x.ProductModel.ProductModelMedias.OrderBy(pm => pm.Order).First().Media.FileName,
                Title = x.ProductModel.JpProductTitle!,
                BrandImage = x.ProductModel.Product.Brand!.BrandMedias.OrderBy(bm => bm.Order).First().Media.FileName,
                CategoryTitle = x.ProductModel.Product.Category.Name,
                Price = x.ProductModel.SellPrice!.Value,
                JpProductId = x.ProductModel.JpProductId!.Value,
                CountInInvoiceDraft = x.Count
            })
            .ToListAsync();

        if (result.Data.Products.Any())
        {
            var jpProductIds = result.Data.Products.Select(x => x.JpProductId).ToList();
            var idsString = string.Join(",", jpProductIds);

            await using var connection = new SqlConnection(ConstantKeys.JpConnectionString);
            var jpQuery = @$"
                                SELECT
                                    ssd.[ID], 
                                    CAST(ssd.[Income] - ssd.[Outcome] AS INT) AS ProductStock
                                FROM 
                                    [StoreServiceDef] ssd
                                JOIN 
                                    [ServicePrice] sp ON ssd.ServicePriceId = sp.ID
                                WHERE 
                                    ssd.[ID] IN ({idsString});
                                ";
            // گرفتن موجودی محصولات از جهان پیوند
            await using var command = new SqlCommand(jpQuery, connection);
            connection.Open();
            await using var reader = await command.ExecuteReaderAsync();
            while (reader.Read())
            {
                var id = reader.GetInt32(reader.GetOrdinal("ID"));
                var productStock = reader.GetInt32(reader.GetOrdinal("ProductStock"));
                var productModel = result.Data.Products.First(x => x.JpProductId == id);
                productModel.InStock = productStock > 0;
                productModel.SetStockStatus(productStock);
                productModel.JpProductId = -1;
                if (_httpContextAccessor.HttpContext.IsCurrentUserHasManagerRole())
                {
                    productModel.JpProductStock = productStock;
                }
            }
        }
        return result;
    }
}