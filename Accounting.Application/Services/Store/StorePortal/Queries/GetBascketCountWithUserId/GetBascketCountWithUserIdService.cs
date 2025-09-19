using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetBascketCountWithUserId;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.StorePortal.Queries.GetBascketCountWithUserId;

public class GetBascketCountWithUserIdService : IGetBascketCountWithUserIdService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetBascketCountWithUserIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<ResultStorePortalBascketCountWithUserDto> GetBascketCountWithUserId()
    {
        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        long ProductCount = 0;
        long AllProductCount = 0;
        StorePortalGetBascketCountWithUserIdDto BascketFavoriteStoreProductModels =
            _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                .Where(x => x.UserInfoId == UserId && x.Confirm == false)
                .Select(x => new StorePortalGetBascketCountWithUserIdDto
                {
                    Code = x.Code,
                    lstPM = x.BascketFavoriteStoreProductModels.Select(PM => new StorePortalBascketFavoriteStoreProductModelsForBasketCountDto
                    {
                        Count = PM.Count,
                    }).ToList(),
                }).FirstOrDefault();
        if (BascketFavoriteStoreProductModels != null)
        {
            foreach (var item in BascketFavoriteStoreProductModels.lstPM)
            {
                ProductCount++;
                AllProductCount += item.Count;
            }
        }
        return new ResultDto<ResultStorePortalBascketCountWithUserDto>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = new ResultStorePortalBascketCountWithUserDto
            {
                ProductCount = ProductCount,
                AllProductCount = AllProductCount
            },
        };
    }
}
