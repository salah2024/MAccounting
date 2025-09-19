using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;

public class DeleteProductModelFromBasketService : IDeleteProductModelFromBasketService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public DeleteProductModelFromBasketService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto DeleteProductModelFromBasket(DeleteProductModelFromBasketDto request)
    {
        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        clsUserBascketFavoriteStore BascketFavoriteStoreProductModels =
            _context.UserBascketFavoriteStores
                .Include(x => x.BascketFavoriteStoreProductModels).ThenInclude(x => x.ProductModelStock.ProductModel).Where(x => x.UserInfoId == UserId)
                .FirstOrDefault();
        if (BascketFavoriteStoreProductModels != null)
        {
            foreach (var item in BascketFavoriteStoreProductModels.BascketFavoriteStoreProductModels)
            {
                if (item.ProductModelStockId == request.ProductModelStockId)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = DateTime.Now;
                    break;
                }
            }
        }
        _context.SaveChanges();

        return new ResultDto
        {
            IsSuccess = true,
            Message = "delete was done correctly"
        };
    }
}