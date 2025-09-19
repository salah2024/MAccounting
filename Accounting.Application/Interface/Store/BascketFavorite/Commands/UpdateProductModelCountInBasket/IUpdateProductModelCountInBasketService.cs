using Accounting.Application.Services.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;

public interface IUpdateProductModelCountInBasketService
{
    ResultDto UpdateProductModelCountInBasket(UpdateProductModelCountInBasketDto Request);
}
