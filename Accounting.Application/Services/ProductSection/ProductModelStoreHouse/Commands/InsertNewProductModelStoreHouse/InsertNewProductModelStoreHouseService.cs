using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertNewProductModelStoreHouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.InsertNewProductModelStoreHouse;



public class InsertNewProductModelStoreHouseService : IInsertNewProductModelStoreHouseService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewProductModelStoreHouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertNewProductModelStoreHouse(NewProductModelStoreHouseFrm reqFrm)
    {
        try
        {
            bool blnCheckIsNode = _context.Storehouses.Any(x => x.ParentId == reqFrm.StoreHouseId);
            if (!blnCheckIsNode)
            {
                bool blnCheck = _context.ProductModelStorehouses.Any(x => x.ProductModelId == reqFrm.ProductModelId
                                                                          && x.StorehouseId == reqFrm.StoreHouseId);
                if (!blnCheck)
                {
                    clsProductModelStorehouse ProductModelStoreHouse = new clsProductModelStorehouse()
                    {
                        ProductModelId = reqFrm.ProductModelId,
                        StorehouseId = reqFrm.StoreHouseId,
                        FromDate = DateTime.Now
                    };
                    _context.ProductModelStorehouses.Add(ProductModelStoreHouse);
                    _context.SaveChanges();
                    return new ResultDto
                    {
                        IsSuccess = true,
                        Message = "insert was done correctly",
                    };
                }
                else
                {
                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = "the productmodel inserted before in the selected storehouse",
                    };
                }
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "the selected storehouse must be node",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}