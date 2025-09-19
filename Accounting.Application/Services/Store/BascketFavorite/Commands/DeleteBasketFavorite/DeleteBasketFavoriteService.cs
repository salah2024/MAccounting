using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Commands.DeleteBasketFavorite;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.BascketFavorite.Commands.DeleteBasketFavorite;

public class DeleteBasketFavoriteService : IDeleteBasketFavoriteService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public DeleteBasketFavoriteService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
    public ResultDto DeleteBasketFavorite()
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
            BascketFavoriteStoreProductModels.IsDeleted = true;
            BascketFavoriteStoreProductModels.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "delete was done correctly"
            };
        }
}