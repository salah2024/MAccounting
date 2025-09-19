using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.StorePortalInsertProductModelInBasket;
using Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;
using Accounting.Application.Services.Store.BascketFavorite.Forms;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Store.BascketFavorite.Commands.StorePortalInsertProductModelInBasket;

public class StorePortalInsertProductModelInBasketService : IStorePortalInsertProductModelInBasketService
{
    private IDataBaseContext _context;
    private IHttpContextAccessor _httpContextAccessor;
    private IDateTimeService _dateTimeService;

    public StorePortalInsertProductModelInBasketService(IDataBaseContext context,
            IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private string GetGenerateCode()
    {
        var getLastCode1 = _context.UserBascketFavoriteStores.Select(item => new UserBascketFavoriteStoreDto
        {
            Code = item.Code,
            dCode = decimal.Parse(item.Code),
        }).ToList();
        var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode).FirstOrDefault();

        string strNewCode = 1.ToString("00000000");
        if (getLastCode != null)
            strNewCode = ((long.Parse(getLastCode.Code) + 1).ToString("00000000"));

        return strNewCode;
    }

    public ResultDto InsertProductModelInBasket(InsertProductModelInBasketFrm request)
    {
        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        DateTime _now = _dateTimeService.GetDateTimeNow();
        clsUserBascketFavoriteStore Bascket =
            _context.UserBascketFavoriteStores.FirstOrDefault(x => x.UserInfoId == UserId && x.Confirm == false);
        Guid UserBascketFavoriteStoreId = new Guid();
        if (Bascket == null)
        {
            UserBascketFavoriteStoreId = Guid.NewGuid();
            clsUserBascketFavoriteStore UserBascketFavoriteStore
                = new clsUserBascketFavoriteStore
                {
                    ID = UserBascketFavoriteStoreId,
                    Type = 1,
                    Code = GetGenerateCode(),
                    UserInfoId = UserId,
                    InsertDateTime = _now,
                };
            _context.UserBascketFavoriteStores.Add(UserBascketFavoriteStore);
        }
        else
        {
            UserBascketFavoriteStoreId = Bascket.ID;
        }

        foreach (var item in request.lstProductModelStock)
        {
            clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels = new clsBascketFavoriteStoreProductModels
            {
                ProductModelStockId = item.ProductModelStockId,
                Count = item.Count,
                UserBascketFavoriteStoreId = UserBascketFavoriteStoreId,
                InsertDateTime = _now,
            };
            _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
        }

        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = "insert was done correctly"
        };
    }
}

