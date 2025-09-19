using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;
using Accounting.Application.Services.Store.BascketFavorite.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Store.BascketFavorite;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;

public class InsertNewUserBascketService : IInsertNewUserBascketService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewUserBascketService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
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
            strNewCode = (long.Parse(getLastCode.Code + 1).ToString("00000000"));

        return strNewCode;
    }

    public ResultDto InsertNewUserBascket(InsertNewBascketFrm request)
    {
        try
        {
            clsUserBascketFavoriteStore Bascket =
                _context.UserBascketFavoriteStores.FirstOrDefault(x => x.UserInfoId == request.UserId && x.Confirm == true);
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
                        UserInfoId = request.UserId
                    };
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
                };
                _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
            }

            return new ResultDto
            {
                IsSuccess = true,
                Message = "insert was done correctly"
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while inserting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}