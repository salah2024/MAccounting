using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;
using Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascket;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;

public class UpdateProductModelCountInBasketService : IUpdateProductModelCountInBasketService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public UpdateProductModelCountInBasketService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private long CalculateUnitCount(List<UnitForPMAddToBasketDto> lstUnit, int Level)
    {
        long Count = 1;
        bool blnCheck = false;
        for (int i = lstUnit.Count - 1; i >= 1; i--)
        {
            if (!blnCheck)
            {
                if (lstUnit[i].Level == Level)
                {
                    blnCheck = true;
                }
            }
            if (blnCheck)
                Count *= (lstUnit[i].Count == 0 ? 1 : lstUnit[i].Count);
        }
        return Count;
    }

    public ResultDto UpdateProductModelCountInBasket(UpdateProductModelCountInBasketDto Request)
    {
        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        clsUserBascketFavoriteStore BascketFavoriteStoreProductModels =
        _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
        .Where(x => x.UserInfoId == UserId && x.Confirm == false).FirstOrDefault();

        if (BascketFavoriteStoreProductModels == null)
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = "can not find basket for this user"
            };
        }
        ProductModelUnitForPMAddToBasketDto ProductModel = _context.ProductModelStocks
                .Where(x => x.ID == Request.ProductModelStockID)
                .Select(PMS => new ProductModelUnitForPMAddToBasketDto
                {
                    ProductModelId = PMS.ProductModel.ID,
                    lstProductModelUnits = PMS.ProductModel.ProductModelUnits.Where(x => x.IsActive == true)
                        .Select(Units => new UnitForPMAddToBasketDto
                        {
                            Count = Units.Count,
                            Level = Units.Level,
                            UnitId = Units.UnitId,
                            UnitName = Units.BaseInfo.Name
                        }).OrderBy(xx => xx.Level).ToList()
                }).FirstOrDefault();
        long lngCount = 0;
        string[] strUnitCount = Request.UnitCount.Split(',');
        foreach (var Unit in ProductModel.lstProductModelUnits)
        {
            foreach (var item in strUnitCount)
            {
                if (item != "")
                {
                    string[] str = item.Split('_');
                    if (str[1] != "0")
                    {
                        if (str[0] == Unit.UnitName)
                        {
                            lngCount += long.Parse(str[1]) * CalculateUnitCount(ProductModel.lstProductModelUnits, Unit.Level);
                        }
                    }
                }
            }
        }

        if (BascketFavoriteStoreProductModels != null)
        {
            foreach (var item in BascketFavoriteStoreProductModels.BascketFavoriteStoreProductModels)
            {
                if (item.ProductModelStockId == Request.ProductModelStockID)
                {
                    if (Request.Type == 1)
                    {
                        item.Count += lngCount;
                    }
                    else if (Request.Type == 2)
                    {
                        if ((item.Count - lngCount) > 0)
                        {
                            item.Count -= lngCount;
                        }
                    }
                    else if (Request.Type == 5)
                    {
                        item.Count = lngCount;
                    }
                    break;
                }
            }
        }

        return new ResultDto
        {
            IsSuccess = true,
            Message = "insert was done correctly"
        };
    }
}