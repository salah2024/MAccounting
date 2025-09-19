using Accounting.Application.Interface.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;

public class GetProductModelsService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IGetProductModelsService
{
    public async Task<ResultDto<ResultGetProductModelsAndOtherDataForPageDto>> ExecuteAsync(RequestGetProductModelsDto request)
    {
        var result = new ResultDto<ResultGetProductModelsAndOtherDataForPageDto>
        {
            Data = new()
        };

        if (request.CustomerPlaceInfoId != null)
        {
            var customerPlaceInfo = await context.CustomerPlaceInfo
                .Where(x => x.ID == request.CustomerPlaceInfoId)
                .Select(x => new
                {
                    Owner = x.UserInfo.FirstName + " " + x.UserInfo.LastName,
                    Title = x.Name
                })
                .FirstOrDefaultAsync();
            if (customerPlaceInfo is null)
            {
                return result;
            }
            result.Data.CustomerPlaceOwner = customerPlaceInfo.Owner;
            result.Data.CustomerPlaceTitle = customerPlaceInfo.Title;

            result.Data.CustomerPlaceProductsInInvoiceDraft = await context.CustomerPlaceInvoiceDraftProducts
                .Where(x => !x.CustomerPlaceInvoiceDraft.IsConfirm)
                .Where(x => x.CustomerPlaceInvoiceDraft.IsConfirm)
                .Select(x => new ResultGetProductModelsDto()
                {
                    Id = x.ID,
                    Image = x.ProductModel.ProductModelMedias.OrderBy(pm => pm.Order).First().Media.FileName,
                    CategoryTitle = x.ProductModel.Product.Category.Name,
                    InStock = x.ProductModel.StockQuantity > 0,
                    BrandImage = x.ProductModel.Product.Brand!.BrandMedias.OrderBy(bm => bm.Order).First().Media
                        .FileName,
                    JpProductId = x.ProductModel.JpProductId!.Value,
                    Price = x.ProductModel.SellPrice,
                    Title = x.ProductModel.JpProductTitle ?? x.ProductModel.Name
                }).ToListAsync();
        }

        // آیدی دسته بندی اشانتیون
        var sampleId = Guid.Parse("0A9F447F-13FF-451A-8623-EF3FC0C538DD");

        // محصولاتی که دسته بندی اشانتیون دارند را ایگنور میکنیم
        var query = context.ProductModels
            .Where(x => x.Product.CategoryId != sampleId)
            .AsNoTracking()
            .Where(x => request.FromIraq || x.JpProductId != null);
        if (request.BrandId != null)
        {
            query = query.Where(x => x.Product.BrandId == request.BrandId);
        }

        request.ProductTitle = request.ProductTitle?.Trim();
        if (request.ProductTitle is { Length: > 0 })
        {
            query = query.Where(x => x.JpProductTitle!.Contains(request.ProductTitle));
        }

        //if (request.OnlyInStockProducts)
        //{
        //    query = query.Where(x => x.StockQuantity > 0);
        //}

        if (request is { CategoryId: not null, GuildId: not null })
        {
            if (!await context.CategoriesGuilds.AnyAsync(x =>
                    x.GuildId == request.GuildId && x.CategoryId == request.CategoryId))
            {
                return result;
            }
        }
        else if (request is { CategoryId: null, GuildId: null })
        {
            result.Data.Guilds = await context.Guilds.ToDictionaryAsync(x => x.ID, x => x.Name);
            result.Data.Categories = await context.Categories.ToDictionaryAsync(x => x.ID, x => x.Name);
        }
        else if (request is { CategoryId: null, GuildId: not null })
        {
            result.Data.Categories = await context.Categories
                .Where(x => x.CategoryGuilds.Any(cg => cg.GuildId == request.GuildId))
                .ToDictionaryAsync(x => x.ID, x => x.Name);
        }
        else if (request is { CategoryId: not null, GuildId: null })
        {
            result.Data.Categories = await context.Guilds
                .Where(x => x.CategoryGuilds.Any(cg => cg.GuildId == request.CategoryId))
                .ToDictionaryAsync(x => x.ID, x => x.Name);
        }

        if (request.CategoryId != null)
        {
            query = query.Where(x => x.Product.CategoryId == request.CategoryId);
        }

        if (request.GuildId != null)
        {
            query = query.Where(x => x.Product.ProductsGuilds.Any(pg => pg.GuildId == request.GuildId));
        }

        request.UserLanguageId ??= httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var isCurrentUserHasManagerRole = (httpContextAccessor.HttpContext.User.Identity.IsAuthenticated && httpContextAccessor.HttpContext.IsCurrentUserHasManagerRole());
        var paginationResult = await query.Select(x => new ResultGetProductModelsDto()
        {
            Id = x.ID,
            Image = x.ProductModelMedias.OrderBy(pm => pm.Order).First().Media.FileName,
            CategoryTitle = x.Product.Category.CategoryTranslates
                .Where(ct => ct.LanguageId == request.UserLanguageId)
                .Select(ct => ct.Name)
                .FirstOrDefault() ?? x.Product.Category.Name,
            InStock = x.StockQuantity > 0,
            BrandImage = x.Product.Brand!.BrandMedias.OrderBy(bm => bm.Order).First().Media.FileName,
            JpProductId = request.FromIraq ? 0 : x.JpProductId!.Value,
            Price = x.SellPrice,
            Title = request.FromIraq ?
                (x.Product.ProductTranslates
                    .Where(pt => pt.LanguageId == request.UserLanguageId)
                    .Select(pt => pt.Name)
                    .FirstOrDefault() ?? x.Product.Name) + " " +
                (x.ProductModelTranslates
                    .Where(pt => pt.LanguageId == request.UserLanguageId)
                    .Select(pt => pt.Name)
                    .FirstOrDefault() ?? x.Name)
                : x.JpProductTitle ?? x.Name,
            JpProductStock = request.FromIraq ? x.ProductModelStocks.Sum(pms => pms.StockCount) : null
        }).OrderByDescending(x => x.InStock)
            .GenericPaginationAsync(new RequestPagination(request.PageNumber, PageItemsCount.Twenty));
        result.Data.ProductModels = await paginationResult.Query.AsNoTracking().ToListAsync();

        if (request.FromIraq)
        {
            foreach (var productModel in result.Data.ProductModels)
            {
                productModel.SetStockStatus(productModel.JpProductStock!.Value);
            }
        }

        // برای مثال محصولات 1 و 2 و 3 را میخواهیم نمایش دهیم
        // حال باید بررسی کنیم که چه تعداد از این محصولات قبلا به پیش فاکتور اضافه شده است

        if (httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
        {
            var productIds = result.Data.ProductModels.Select(x => x.Id).ToList();

            List<ProductsInInvoiceDraftDto> productsInInvoiceDraft;
            var userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
            if (request.CustomerPlaceInfoId != null)
            {
                productsInInvoiceDraft = await context.CustomerPlaceInvoiceDrafts
                    .AsNoTracking()
                    .Where(x => !x.IsConfirm)
                    .Where(x => x.CustomerPlaceId == request.CustomerPlaceInfoId)
                    .SelectMany(x => x.Products)
                    .Where(x => productIds.Contains(x.ProductModelId))
                    .Select(x => new ProductsInInvoiceDraftDto
                    {
                        ProductModelId = x.ProductModelId,
                        Count = x.Count
                    }).ToListAsync();
            }
            else
            {
                productsInInvoiceDraft = await context.InvoiceDrafts
                    .AsNoTracking()
                    .Where(x => !x.IsConfirm)
                    .Where(x => x.UserId == userId)
                    .SelectMany(x => x.Products)
                    .Where(x => productIds.Contains(x.ProductModelId))
                    .Select(x => new ProductsInInvoiceDraftDto
                    {
                        ProductModelId = x.ProductModelId,
                        Count = x.Count
                    }).ToListAsync();
            }
            // هر محصول چه تعدادی از آن داخل "پیش فاکتور" است
            foreach (var productModel in result.Data.ProductModels)
            {
                var productModelInInvoiceDraft =
                    productsInInvoiceDraft.FirstOrDefault(x => x.ProductModelId == productModel.Id);
                if (productModelInInvoiceDraft != null)
                {
                    productModel.CountInInvoiceDraft = productModelInInvoiceDraft.Count;
                }
            }

            if (!request.FromIraq)
            {
                var jpProductIds = result.Data.ProductModels.Select(x => x.JpProductId).ToList();
                var idsString = string.Join(",", jpProductIds);
                if (!idsString.Any())
                {
                    idsString = "-1";
                }

                await using var connection = new SqlConnection(ConstantKeys.JpConnectionString);
                var jpQuery = @$"
                                SELECT
                                    ssd.[ID], 
                                    CAST(ssd.[Income] - ssd.[Outcome] AS INT) AS ProductStock
                                FROM 
                                    [StoreServiceDef] ssd
                                JOIN 
                                    [ServicePrice] sp ON ssd.ServicePriceId = sp.ID
                                JOIN 
                                    [Service] s ON sp.ServiceId = s.ID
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
                    var productModel = result.Data.ProductModels.First(x => x.JpProductId == id);
                    productModel.InStock = productStock > 0;
                    productModel.Price = productModel.InStock ? productModel.Price : null;
                    productModel.SetStockStatus(productStock);
                    productModel.JpProductId = -1;
                    if (httpContextAccessor.HttpContext.IsCurrentUserHasManagerRole())
                    {
                        productModel.JpProductStock = productStock;
                    }
                }
            }
        }
        result.ListCount = paginationResult.ItemsCount;
        if (request.LoadOtherData)
        {
            result.Data.Brands = await context.Brands.Select(x => new ResultGetBrandForShowInProductListDto
            {
                Id = x.ID,
                Image = x.BrandMedias.OrderBy(pm => pm.Order).First().Media.FileName,
                Title = x.BrandTranslates
                    .Where(bt=>bt.LanguageId == request.UserLanguageId)
                    .Select(bt => bt.Name).FirstOrDefault() ?? x.Name
            }).ToListAsync();
        }
        result.IsSuccess = true;
        return result;
    }
}

public class ProductsInInvoiceDraftDto
{
    public int Count { get; set; }

    public Guid ProductModelId { get; set; }
}