using Accounting.Application.Services.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;

public interface IDeleteProductModelFromBasketService
{
    ResultDto DeleteProductModelFromBasket(DeleteProductModelFromBasketDto request);
}