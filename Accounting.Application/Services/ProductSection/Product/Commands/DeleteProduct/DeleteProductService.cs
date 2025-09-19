using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProduct;
using Accounting.Common.Dto;
using Accounting.Common.Constants;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Product.Commands.DeleteProduct;

public class DeleteProductService : IDeleteProductService
{
    private readonly IDataBaseContext _context;
    private readonly IDateTimeService _dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DeleteProductService(
        IDataBaseContext context,
        IDateTimeService dateTimeService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _dateTimeService = dateTimeService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ResultDto> DeleteProduct(RequestDeleteProductDto request)
    {
        var result = new ResultDto();

        var productToRemove = _context.Products
            .Include(x => x.ProductsGuilds)
            .Include(x => x.ProductCategories)
            .SingleOrDefault(c => c.ID == request.Id);

        if (productToRemove is null)
        {
            result.Message = ConstantKeys.RecordNotFound;
            return result;
        }

        var allProductModels = _context.ProductModels.Where(x => x.ProductId == request.Id).ToList();
        List<Guid> lstProductModelId = allProductModels.Select(x => x.ID).ToList();
        var checkIsUsed =
            _context.ProductModelStoreHouseReceipts.Any(x => lstProductModelId.Contains(x.ProductModelId));

        var now = _dateTimeService.GetDateTimeNow();
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();

        if (!checkIsUsed)
        {
            productToRemove.IsDeleted = true;
            productToRemove.RemoveDateTime = now;
            productToRemove.DeleterId = userId;
            foreach (var item in allProductModels)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = now;
                item.DeleterId = userId;
            }

            // غیر فعال کردن صنف های محصول
            foreach (var productGuild in productToRemove.ProductsGuilds)
            {
                productGuild.RemoveDateTime = now;
                productGuild.IsDeleted = true;
                productGuild.DeleterId = userId;
            }

            // غیر فعال کردن دسته بندی های محصول
            foreach (var productCategory in productToRemove.ProductCategories)
            {
                productCategory.RemoveDateTime = now;
                productCategory.IsDeleted = true;
                productCategory.DeleterId = userId;
            }

            await _context.SaveChangesAsync();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }

        //var checkProductInProductModel =
        //    _context.ProductModels.FirstOrDefault(a => a.ProductId == request.Id);

        //if (checkProductInProductModel.Name == "WithoutModel")
        //{
        //    Product.IsDeleted = true;
        //    Product.RemoveDateTime = DateTime.Now;
        //    _context.SaveChanges();
        //    return new ResultDto()
        //    {
        //        IsSuccess = true,
        //        Message = "Delete was successful"
        //    };
        //}
        return new ResultDto
        {
            IsSuccess = false,
            Message = "Product Used In StorehouseReceipt, deletion is not possible"
        };
    }
}