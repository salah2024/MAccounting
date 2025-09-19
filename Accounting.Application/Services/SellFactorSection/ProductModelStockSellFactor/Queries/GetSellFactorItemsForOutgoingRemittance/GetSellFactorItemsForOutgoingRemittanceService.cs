using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelStockSellFactor.Queries.GetSellFactorItemsForOutgoingRemittance;

public class GetSellFactorItemsForOutgoingRemittanceService(
    IDataBaseContext context,
    IMapper mapper,
    IHttpContextAccessor httpContextAccessor)
    : IGetSellFactorItemsForOutgoingRemittanceService
{
    private readonly IDataBaseContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<(List<ResultSellFactorItemForOutgoingRemittanceDto> Items, long ListCount)> ExecuteAsync(RequestGetFactorItemForOutgoingRemittanceDto request)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        // کوئری
        var query = _context.ProductModelStockSellFactors
            .Where(x => x.SellFactor.Confirm == true)
            .Where(x => request.FactorIds.Contains(x.SellFactorId));

        // عنوان محصول
        var productTitle = request.ProductTitle?.Trim();
        if (!string.IsNullOrWhiteSpace(productTitle))
        {
            query = query.Where(x =>
                x.ProductModelStock.ProductModel.ProductModelTranslates.Any(pt => pt.LanguageId == userLanguageId)
                    ? x.ProductModelStock.ProductModel.ProductModelTranslates
                        .First(pt => pt.LanguageId == userLanguageId).Name.Contains(productTitle)
                    : x.ProductModelStock.ProductModel.Name.Contains(productTitle));
        }

        // صفحه بندی
        var paginationResult = await query
            .OrderByDescending(x => x.SellFactor.InsertDateTime)
            .GroupBy(x => x.ProductModelStock.ProductModel.ProductId)
            .GenericPaginationAsync(request.Pagination);

        // کوئری نهایی
        var finalQuery = await paginationResult.Query
            .Select(x => new ResultSellFactorItemForOutgoingRemittanceDto
            {
                // عنوان محصول
                ProductTitle = x.First().ProductModelStock.ProductModel.Product.ProductTranslates
                    .Where(pt => pt.LanguageId == userLanguageId)
                    .Select(pt => pt.Name)
                    .FirstOrDefault() ?? x.First().ProductModelStock.ProductModel.Product.Name,

                // عنوان دسته بندی
                CategoryTitle = x.First().ProductModelStock.ProductModel.Product.Category.CategoryTranslates
                    .Where(ct => ct.LanguageId == userLanguageId)
                    .Select(ct => ct.Name)
                    .FirstOrDefault() ?? x.First().ProductModelStock.ProductModel.Product.Category.Name,

                // مدل های محصول
                ProductModelTitles = x.GroupBy(pmsf => pmsf.ProductModelStock.ProductModelId)
                    .Select(g => g.First().ProductModelStock.ProductModel.ProductModelTranslates
                        .Where(pmt => pmt.LanguageId == userLanguageId)
                        .Select(pmt => pmt.Name)
                        .FirstOrDefault() ?? g.First().ProductModelStock.ProductModel.Name)
                    .ToList(),

                // عنوان انبار
                //StorehouseTitle = x.Select(s => s.ProductModelStock.Storehouse.StorehouseTranslates
                //    .Where(st => st.LanguageId == LanguageId)
                //    .Select(st => st.Name).FirstOrDefault() ?? s.ProductModelStock.Storehouse.Name).ToList(),

                StorehouseTitles = x.GroupBy(pmsf => pmsf.ProductModelStock.StorehouseId)
                    .Select(g => g.First().ProductModelStock.Storehouse.StorehouseTranslates
                        .Where(st => st.LanguageId == userLanguageId)
                        .Select(st => st.Name)
                        .FirstOrDefault() ?? g.First().ProductModelStock.Storehouse.Name)
                    .ToList(),

                // تعداد کل
                Count = x.Sum(pm => pm.Count),
                //ProductProperties = x.First().ProductModelStock.ProductModel.ProductModelPropertySubProperties
                //    .Select(pt => pt.PropertySubProperty)
            }).ToListAsync();
        return (finalQuery, paginationResult.ItemsCount);
    }
}