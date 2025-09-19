using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.UpdateProductModelStorehouse;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.UpdateProductModelStorehouse;

public class UpdateProductModelStorehouseService : IUpdateProductModelStorehouseService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateProductModelStorehouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateProductModelStorehouse(UpdateProductModelStorehouseFrm reqFrm)
    {
        try
        {
            clsProductModelStorehouse currentProductModelStorehouse =
                _context.ProductModelStorehouses.FirstOrDefault(x => x.ID == reqFrm.Id);
            if (currentProductModelStorehouse != null)
            {
                bool blnCheckIsNode = _context.Storehouses.Any(x => x.ParentId == reqFrm.StorehouseId);
                if (!blnCheckIsNode)
                {
                    bool blnCheckUseInProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
                        .Any(x => x.ProductModelId == currentProductModelStorehouse.ProductModelId);
                    if (!blnCheckUseInProductModelStoreHouseReceipt)
                    {
                        bool blnCheck = _context.ProductModelStorehouses.Any(x => x.ProductModelId == currentProductModelStorehouse.ProductModelId
                            && x.StorehouseId == reqFrm.StorehouseId);
                        if (!blnCheck)
                        {
                            currentProductModelStorehouse.ToDate = DateTime.Now;
                            currentProductModelStorehouse.IsActive = false;
                            clsProductModelStorehouse ProductModelStoreHouse = new clsProductModelStorehouse()
                            {
                                ProductModelId = currentProductModelStorehouse.ProductModelId,
                                StorehouseId = reqFrm.StorehouseId,
                                FromDate = DateTime.Now
                            };
                            _context.ProductModelStorehouses.Add(ProductModelStoreHouse);
                            _context.SaveChanges();

                            return new ResultDto()
                            {
                                IsSuccess = true,
                                Message = "Update was successful"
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
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = "can not change,the item use in storehouse receipt"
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
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "The record was not found"
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);

            string strMessage = "An error occurred while updating";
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
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}